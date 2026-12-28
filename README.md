# LenovoLegionToolkit Plugins: CustomFanCurve fixes for Legion 5 16IRX9

This is a fork of [LenovoLegionToolkit-Team/LenovoLegionToolkit-Plugins](https://github.com/LenovoLegionToolkit-Team/LenovoLegionToolkit-Plugins). It fixes the **CustomFanCurve** plugin on Lenovo Legion models whose firmware handles WMI fan control differently from what the plugin expects.

## Why this fork exists

On a **Legion 5 16IRX9** (machine type 83DG, BIOS NMCN34WW), the upstream plugin's Smart Auto (AI) mode did not work well:

- At idle, the fans burst by up to +1,500 RPM from any powerdraw rise although temps rose only by 1-2C.
- The fans never settled. At idle the BIOS took over and wandered between 1,700 and 1,900 RPM.
- Target 0 RPM is not supported.
- In games, the fans swung up and down with every temperature peak.

This README covers only what this fork changes. For everything else, see the [upstream README](https://github.com/LenovoLegionToolkit-Team/LenovoLegionToolkit-Plugins).

Only the 16IRX9 has been tested. Other Legion models with the same firmware behaviour are likely affected too.

## What was wrong in the upstream plugin

**1. Keep-alive writes made the fans oscillate.**
With "Always write RPM" on, the plugin re-sent the same value every 2.5 seconds. Each write restarted the firmware's speed regulation. At a steady target the fan dipped and overshot between 1,200 and 1,500 RPM, in step with the writes.

**2. Smart Auto reacted to short power spikes.**
Up to 40% of the fan speed came straight from the momentary CPU power draw, with no smoothing. Opening an app was enough to make the fans burst.

**3. Smart Auto handed idle control to the BIOS.**
At idle, the Smart Auto target (about 885 RPM) was below the fan minimum. The plugin then wrote `0`, which on Lenovo firmware means "BIOS, take over". It re-sent that every 2.5 seconds, so the BIOS's own fluctuating idle speed ran the fans.

**4. Smart Auto's power range was fixed at 20–65 W.**
The GPU in this laptop draws up to 140 W, so any game counted as full load. That kept the GPU fan near maximum regardless of how hard the GPU was actually working.

## What was fixed and how

| Problem | Fix |
|---|---|
| 1. Keep-alive oscillation | Turn off the existing `AlwaysWriteRpm` setting. No code change needed. |
| 2. Power spikes | New *ramp gate* between Smart Auto and the fans, described below. On by default, with a **Spike Filter** switch under Settings → Advanced. |
| 3. BIOS idle handoff | New **Hold Minimum Speed at Idle** switch under Settings → Advanced (off by default). When on, Smart Auto holds the fan minimum instead of writing `0`. Custom curve mode is unchanged. |
| 4. Fixed power range | Idle and full-load watts are now settings, separately for CPU and GPU. |
| Confusing settings | Settings that Smart Auto ignores are now greyed out with a "Not used while Smart Auto is on" note: calculation interval, hysteresis, step-down gliding and spin-up boost. |
| Sensor source hidden in Smart Auto | Smart Auto reads each fan's sensor source, but turning it on hid the curve editor, and the sensor dropdown with it. A fan left on "Average of CPU / GPU" from curve mode kept that setting with no way to see or change it. The Smart Auto dashboard now shows a sensor dropdown for each fan. The options were renamed to say what they follow: the old "System Default (Auto)" is now named after the fan's own chip (**CPU temperature** or **GPU temperature**), and the others read **Hotter of CPU and GPU** and **Average of CPU and GPU**. |
| Fans stopped after Fn+Q | Switching from Custom to Balance mode with Fn+Q left both fans stopped and the CPU throttled to about 400 MHz. The firmware takes the fans back by itself about 3 s after a mode switch, and the plugin's hand-back write, sent 0.3 s after the switch, interfered. The plugin now waits until 5 s have passed since the last mode switch (each further Fn+Q press restarts the wait) and hands back only if the fans are still at its speeds. With "apply to all power modes" on, it re-sends its targets once the firmware has settled. |
| Fans stopped after a mode switch | In 3 of 8 logged switches out of Custom mode, the firmware did not take the fans back and left both at 0 RPM. The plugin read that as "firmware has taken over" and left them stopped. A fan the plugin was driving that reads 0 RPM after the settle wait now also gets the hand-back. 5 s later the debug log records each fan's speed (`ModeSwitch: after hand-back`). |
| Plugin active after wakeup outside Custom mode | On resume, Legion Toolkit tells fan plugins they control the fans again, in every power mode. The plugin then switched on even in Quiet or Balance with "apply to all power modes" off, and the next mode switch could leave the fans stopped. It now re-checks the power mode on resume. |

The ramp gate works like this:
- **Short spikes are ignored.** A higher demand must last 5 seconds before the fans respond. The wait shrinks as the temperature approaches 85°C, so a real heat-up, such as a game starting, gets a fast response. A single hot reading never triggers it.
- **Ramps are smooth.** The fans ramp up gradually. When demand drops, they hold for 3 seconds, then glide down.
- **Games get steadier fans.** Under sustained heat (30-second average of the hotter chip at 72°C or above), the gate switches to longer holds (15 s), a slower glide down and gentler climbs. The fans then stay steady between peaks instead of following every one. In the test game the chip averaged 75–78°C; desktop bursts such as app launches and update checks averaged 67–70°C. An earlier version counted ramp-ups instead (two within 2 minutes), and ordinary desktop use triggered it.
- **Safety isn't delayed.** At 90°C the fans respond instantly, and the 95°C critical override still applies.

**Results on the 16IRX9:**
- Idle: a flat 1,000 RPM instead of the BIOS's 1,700–1,900 RPM.
- Light use: no fan bursts.
- Gaming: fans respond in seconds and stay steadier between peaks.

### Further tuning in this fork only

These changes are on `main` only, not in the upstream proposal. They were checked against 3.5 hours of debug logs from the 16IRX9.

**Duplicate writes are skipped.** In hundreds mode, two different RPM targets can land on the same firmware step (for example 3,110 and 3,140 both become 31). Re-sending the same step restarts the firmware's speed regulation, the same wobble described in problem 1. About 16% of all writes did that. The plugin now treats a change within the same step as no change. A fan that has drifted far from its target is still re-sent its value.

**Fan Speed Sync no longer re-writes every cycle.** Whenever Sync raised a fan's target, it forced a write even when the fan already had that value. It now writes only real changes.

**Acoustic Tuning was adapted.** It offsets the second fan slightly so the two fans don't hum at almost the same pitch (beating).
- **It's skipped at idle.** As shipped, it would have fired in 45% of cycles, and 95% of those were both fans idling at minimum. There it only made the idle GPU fan louder.
- **It no longer toggles.** Once active, it stays on until the fans drift further apart, instead of switching on and off around the 100 RPM threshold.
- **It works in whole firmware steps.** In hundreds mode, a 150 RPM offset rounded unpredictably to +100 or +200 RPM. The second fan is now placed whole 100 RPM steps away, or left alone if the fans already land on different steps.

**EMA temperature smoothing is time-based.** The smoothing factor used to apply per sensor reading, but readings arrive anywhere from 0.5 to over 6 seconds apart. `EmaAlpha` is now the weight per second. At 0.35/s, on this laptop's CPU, it removes about 70% of reading-to-reading jitter (sharp 4°C+ jumps went from 82 to 3 in the test log). On a real heat-up it lags only 2–4°C for a few seconds.

**With EMA on, the safety paths use the smoothed temperature too.** That covers the Thermal Safety Net floor, the ramp urgency and the 90°C emergency bypass. On this CPU an app launch boosts it to 88–97°C for 1–3 seconds. With raw temperatures, the Safety Net floor alone pushed the fans to about 70% for each launch, even though fans can't cool a 2-second spike: the heat sink takes tens of seconds to respond. The 95°C critical override still uses raw readings, as the last line of defence.

**Custom curves can use the spike filter too.** In curve mode the fans followed every short spike. In one logged app launch, a single 78°C CPU reading lifted the CPU fan from 1,850 to 2,200 RPM at once. Curve mode's own settings can't fully prevent that:
- Hysteresis only shifts the curve by 3°C while the fan spins.
- Step-Down Glide slows decreases but not increases, and never holds.
- A lower EMA alpha filters spikes, but it delays real heat-ups and the safety paths too.

A new **Curve Spike Filter** switch under Settings → Advanced (off by default) runs the curve's target through the same ramp gate as Smart Auto, with the same timings. Short spikes are ignored, rises ramp up gradually, decreases hold before gliding down, and sustained heat gets longer holds. The emergency bypass and critical override still apply. Calculation Delay and Step-Down Glide are greyed out while it's on.

**The critical override ignores short spikes.** At 95°C the plugin sends both fans to full speed. It reads raw temperatures, so a 1-second boost spike was enough. In a 1-hour gaming log it fired twice, each time on a single 95–96°C reading while HWiNFO showed the CPU at 83–84°C, and the fans then ran at up to 6,100 RPM for about 30 seconds. The temperature now has to stay at or above the critical temperature for **Critical Temperature Hold** seconds (2 by default; 0 restores the instant override). A real heat-up still gets full speed within 2 seconds, before the CPU's own 97°C throttle point.

**Smart Auto's power range can follow the power mode.** With **Sync with Power Mode** on, the full-load watts come from the active power mode instead of the manual fields: the Custom mode preset in Legion Toolkit, or the firmware's defaults for Quiet, Balance, Performance and Extreme (the same per-mode values Legion Toolkit reads). The CPU uses the long-term power limit, the GPU its TGP plus Dynamic Boost. On the 16IRX9 the firmware reports:

| Mode | CPU full load | GPU full load |
|---|---|---|
| Quiet | 55 W | 65 W |
| Balance | 70 W | 80 W |
| Performance | 100 W | 140 W |
| Extreme | 110 W | 140 W |

Custom mode changes apply on the next cycle, without a restart. Idle power stays manual. The plugin only drives the fans outside Custom mode with **Apply to All Power Modes** on.

**All tuning is in the settings screen.** The spike filter timings, the sustained-heat values, the Smart Auto power range and the critical hold used to be config-file only. They are now under Settings → Advanced, each with a description, in sections that grey out when the feature they belong to is off.

**Saving settings applies them once.** The settings window saved each of its 65 settings separately, and every save rewrote the config file and triggered a power mode check and fan refresh: 70 mode checks within half a second in the debug log. Upstream has since added the same fix (one file write and one refresh per save, only when something changed), and this fork now uses upstream's version.

**Smart Auto has a choice of formula.** Upstream replaced Smart Auto's formula with a fuzzy-logic (Sugeno) controller. It is noticeably quieter when hot, so the laptop runs warmer under load. **Smart Auto Formula** under Settings → Advanced picks between:
- **Classic** (default): this fork's formula. Temperature from 50 to 85°C sets up to 60% of the fan speed, power load adds up to 40%, and 90°C means full speed.
- **Fuzzy**: upstream's controller.

Both read power on the configurable or power-mode-synced range described above. For Fuzzy, the readings are rescaled onto the 20–65 W scale its thresholds were tuned on, so at the default range it behaves exactly as upstream. CPU fan speed as % of maximum, at the default power range:

| Temperature / CPU power | Classic | Fuzzy |
|---|---|---|
| 62°C / 35 W | 34% | 35% |
| 70°C / 60 W | 70% | 54% |
| 78°C / 60 W | 84% | 70% |
| 85°C / 60 W | 96% | 70% |
| 85°C / 10 W | 60% | 28% |

The spike filter, Hold Minimum Speed at Idle and the safety paths work the same with either formula.

**Closed-loop trim.** Firmware regulates the fans to its own idea of a speed, which can sit a step or more off the requested RPM. With **Closed-Loop Trim** on (Settings → Advanced, off by default), once a target has held for **Trim Settle Time** (8 s), the plugin compares the measured RPM with the target. If they differ by more than **Trim Deadband** (150 RPM), it adds half the difference, in whole firmware steps, to the value it writes. It waits another settle period before correcting again, and never corrects by more than **Maximum Trim** (600 RPM). Corrections are learned separately for each 500 RPM band, because the error usually differs between slow and fast speeds. They reset when Legion Toolkit restarts. The debug log records each correction (`trim target=… measured=… commanded=…`). Targets, the dashboard and the write decisions still use the requested speed; only the value sent to the firmware changes.

**Clicking anywhere on a toggle card flips its switch.** As in Windows Settings, a click on the card's title, description or empty space toggles the switch, not only a click on the switch itself. It runs the same code as clicking the switch, so bindings and handlers behave the same. A card is skipped when it has anything else to interact with (a drop-down, number box, slider, button or a second switch), so cards like Always on USB still need their drop-down. The plugin hooks the card control type when it loads, so this applies to every card in Legion Toolkit, including its own pages, and to cards added in later versions, with no change to Legion Toolkit itself.

**Settings for custom curves on this laptop:** turn on **Curve Spike Filter**, keep EMA at 0.35, and leave Hysteresis and Predictive Engine off. Keep the curve flat up to a few degrees above the idle temperature (this CPU idles around 56–61°C), so idle wobble doesn't move the fans.

**Other settings for Smart Auto on this laptop:**

| Setting | Recommendation | Why |
|---|---|---|
| EMA smoothing | **On, 0.35** | Steadier fan targets from a jittery CPU temperature |
| Acoustic Tuning | Optional | Helps only if you hear the fans beating at similar speeds |
| Fan Speed Sync | Off | The CPU does most daily work; Sync would spin up the idle GPU fan. The Thermal Safety Net already brings in both fans above 75°C. |
| Predictive Engine | **Off** | On this CPU it would have fired 77 times in 3.5 hours of desktop use, sending the fans to maximum 39 times |
| Hysteresis | Off | Only applies to curve mode |
| Asymmetric Step-Down | Off | Smart Auto's ramp gate already glides down |
| Spin-Up Boost | Off | Only fires when a fan starts from 0 RPM, which Smart Auto no longer sends |
| Hold Minimum Speed at Idle | **On** | Without it, Smart Auto's idle target falls below the 1,000 RPM minimum, the BIOS takes both fans and runs them together at 1,700–1,900 RPM |
| Sync with Power Mode | **On** | Full load follows the power mode's own limits, so Quiet and Balance don't count a moderate load as full |
| Critical Temperature | **95°C** | 2°C below this CPU's 97°C throttle point, so full speed starts before throttling |
| Critical Temperature Hold | **2 s** | Skips the full-speed bursts from 1-second boost spikes |
| GPU fan sensor source | **GPU temperature** | "Hotter of CPU and GPU" made the GPU fan follow the CPU at idle (about 1,400 instead of 1,000 RPM) for only about 1°C lower CPU idle temperature. GPU temperature keeps the GPU fan silent, and the Thermal Safety Net still brings it in when either chip is above 75°C. Set per fan on the Smart Auto dashboard, or as `SensorSource` in the config (0 own chip, 1 hotter, 2 average). |
| CPU fan sensor source | CPU temperature or Average | Your choice. With the 1,000 RPM idle hold and the CPU under 20 W, the CPU fan rises above 1,000 RPM at about 62°C on **CPU temperature** (about 57°C at 30 W, and at any temperature from about 46 W). The CPU idles around 58–61°C, so light tasks lift it often. On **Average of CPU and GPU** it rises when the average reaches about 60°C, roughly 120 − GPU temperature on the CPU: about 77°C while the GPU sleeps at 43°C. That's quieter but slower to react to CPU-only heat. Either way, the Thermal Safety Net brings it in at about 78°C. These thresholds are calculated from the Smart Auto formula, not measured. |

**Debug log fields.** With Debug Mode on, each `recalc` line in `%LOCALAPPDATA%\LenovoLegionToolkit\log\plugin_LenovoLegionToolkit.Plugin.CustomFanCurve.CustomFanCurveProvider.log` also records:

| Field | Meaning |
|---|---|
| `rawTemp` | The fan's raw sensor temperature |
| `hwMaxRaw` | Raw temperature of the hotter chip |
| `safetyTemp` | The (smoothed) temperature the safety paths use |
| `safeMin` | The Thermal Safety Net's minimum fan speed |
| `cpuW` / `gpuW` | CPU and GPU power draw (−1 when the GPU is powered down) |

### Enabling the fixes

The Spike Filter is on by default. Every other new setting defaults to the upstream behaviour, so nothing else changes until you set it.

Everything is in the settings screen:

- **Settings → Advanced:** turn on **Hold Minimum Speed at Idle** and **Sync with Power Mode** for Smart Auto, and **Curve Spike Filter** for custom curves. On the 16IRX9, also set **Minimum Fan Speed** to 17% (see below). Upstream's **Write RPM in Hundreds** is now detected automatically on first start (it is on for the 16IRX9); check it if the fans run at maximum whatever the target. Without the sync, set **CPU Full-Load Power** to the CPU long-term power limit and **GPU Full-Load Power** to the GPU TGP plus Dynamic Boost (70 W and 140 W in this laptop's Custom mode).
- **Other pages:** turn off **Always Write RPM**, and turn on EMA at 0.35. Set the CPU and GPU fans' sensor source on the Smart Auto dashboard (see the table above).

If your config came from an earlier build of this fork, check **Averaging Time** under Sustained Heat (`SmartSustainedWindowSeconds`). It used to mean "two ramp-ups within this many seconds" (saved as 120). It now sets the averaging time for sustained-heat detection, and 30 is the tested value.

**Minimum fan speed.** The 16IRX9 firmware reports a fan minimum of 0, so the minimum comes from upstream's **Minimum Fan Speed** percentage. 17% of the 5,600 RPM maximum gives 1,000 RPM, the speed the idle hold was tested at; upstream's new default of 15% gives 900 RPM (840 rounded up to the next 100 RPM step). Unlike upstream, which raises every target below the minimum up to it, this fork keeps its own handling: curve targets below the minimum hand the fan back to the BIOS, and Smart Auto with **Hold Minimum Speed at Idle** holds the minimum.

Fixes 1–4 are on the [`fix/wmi-units-and-smart-auto`](https://github.com/OddGentleman/LenovoLegionToolkit-Plugins/tree/fix/wmi-units-and-smart-auto) branch as separate commits, intended for upstream. That branch also carries a units fix that upstream has since added as **Write RPM in Hundreds**. The further tuning is on `main` only. For build instructions, see the [upstream README](https://github.com/LenovoLegionToolkit-Team/LenovoLegionToolkit-Plugins#building).
