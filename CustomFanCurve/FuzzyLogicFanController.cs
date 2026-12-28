using System;
using LenovoLegionToolkit.Lib;

namespace LenovoLegionToolkit.Plugin.CustomFanCurve
{
    public readonly record struct SmartAutoTelemetry(
        SmartAutoThermalLevel ThermalLevel,
        SmartAutoPowerLevel PowerLevel,
        string ThermalState,
        string PowerLoad,
        string Decision);

    public static class FuzzyLogicFanController
    {
        private const float OutputOff = 0f;
        private const float OutputSilent = 15f;
        private const float OutputSpikeDampen = 28f;
        private const float OutputPreemptive = 30f;
        private const float OutputBalanced = 35f;
        private const float OutputActive = 55f;
        private const float OutputAggressive = 78f;
        private const float OutputMax = 100f;

        // The power memberships below were tuned on a 20-65 W idle-to-full-load scale.
        private const float ReferenceIdleW = 20f;
        private const float ReferenceFullW = 65f;

        private enum FuzzyDecision
        {
            Silent,
            Preemptive,
            Balanced,
            Ramping,
            SpikeDampen,
            Active,
            Aggressive,
            MaxOverride
        }

        private readonly record struct FuzzyEvaluation(
            float TargetPercent,
            SmartAutoThermalLevel ThermalLevel,
            SmartAutoPowerLevel PowerLevel,
            FuzzyDecision Decision);

        public static int CalculateSmartRpm(HardwareSensorSnapshot snapshot, float evalTemp, int maxRpm, bool isGpuFan, bool isSystemFan, CustomFanCurveSettings settings)
        {
            if (maxRpm <= 0)
            {
                return 0;
            }

            float targetPercent;
            if (settings.SmartAutoFormula == SmartAutoFormula.Classic)
            {
                targetPercent = CalculateClassicPercent(snapshot, evalTemp, isGpuFan, isSystemFan, settings);
            }
            else
            {
                var (loadValue, isPower, hasLoad, _) = ResolveFanLoad(snapshot, isGpuFan, isSystemFan, settings);
                targetPercent = EvaluateSugeno(evalTemp, loadValue, isPower, hasLoad).TargetPercent;
            }

            return (int)Math.Round(maxRpm * (Math.Clamp(targetPercent, 0f, OutputMax) / OutputMax));
        }

        // Classic Formula: Temperature between 50 and 85 C sets up to 60%, power load (on the configured or synced range)
        // adds up to 40%. Above 55 C at least 15%, below 45 C the fans may stop, at 90 C full speed.
        private const float ClassicLoadShare = 40f;

        private static float GetClassicPowerLoad(float power, int idleW, int fullW)
        {
            if (!IsValid(power)) return -1f;
            float range = Math.Max(1, fullW - idleW);
            return Math.Clamp((power - idleW) / range, 0f, 1f);
        }

        private static float CalculateClassicPercent(HardwareSensorSnapshot snapshot, float temp, bool isGpuFan, bool isSystemFan, CustomFanCurveSettings settings)
        {
            if (temp >= 90) return OutputMax;

            float cpuLoad = GetClassicPowerLoad(snapshot[SensorItem.CpuPower], settings.SmartCpuIdlePowerW, PowerRangeSource.GetCpuFullPowerW(settings));
            float gpuLoad = GetClassicPowerLoad(snapshot[SensorItem.GpuPower], settings.SmartGpuIdlePowerW, PowerRangeSource.GetGpuFullPowerW(settings));
            float powerLoad = isSystemFan ? Math.Max(cpuLoad, gpuLoad)
                : isGpuFan ? (snapshot[SensorItem.GpuPower] > 0 ? gpuLoad : cpuLoad)
                : cpuLoad;

            float loadFactor;
            if (powerLoad < 0)
            {
                float usage = isSystemFan ? Math.Max(snapshot[SensorItem.CpuUtilization], snapshot[SensorItem.GpuUtilization])
                    : isGpuFan ? snapshot[SensorItem.GpuUtilization]
                    : snapshot[SensorItem.CpuUtilization];
                loadFactor = Math.Clamp((usage - 20f) / (70f - 20f), 0f, 1f);
            }
            else
            {
                loadFactor = powerLoad;
            }

            float thermalShare = OutputMax - ClassicLoadShare;
            float thermalPercent = Math.Clamp((temp - 50f) / (85f - 50f) * thermalShare, 0f, thermalShare);
            float targetPercent = thermalPercent + loadFactor * ClassicLoadShare;

            if (temp >= 55 && targetPercent < OutputSilent) targetPercent = OutputSilent;
            if (temp < 45 && targetPercent < OutputSilent) targetPercent = 0;

            return Math.Clamp(targetPercent, 0f, OutputMax);
        }

        public static SmartAutoTelemetry GetGlobalTelemetry(HardwareSensorSnapshot snapshot, CustomFanCurveSettings settings)
        {
            float maxTemp = Math.Max(0f, MaxValid(snapshot[SensorItem.CpuTemperature], snapshot[SensorItem.GpuCoreTemperature]));
            var (loadValue, isPower, hasLoad, displayValue) = ResolveGlobalLoad(snapshot, settings);
            var eval = EvaluateSugeno(maxTemp, loadValue, isPower, hasLoad);

            string thermalLabel = eval.ThermalLevel switch
            {
                SmartAutoThermalLevel.Critical => Resources.Resource.SmartAutoThermalCritical,
                SmartAutoThermalLevel.Hot => Resources.Resource.SmartAutoThermalHot,
                SmartAutoThermalLevel.Warm => Resources.Resource.SmartAutoThermalWarm,
                _ => Resources.Resource.SmartAutoThermalCold
            };

            string powerLabel = eval.PowerLevel switch
            {
                SmartAutoPowerLevel.Heavy => Resources.Resource.SmartAutoPowerHeavy,
                SmartAutoPowerLevel.Light => Resources.Resource.SmartAutoPowerLight,
                _ => Resources.Resource.SmartAutoPowerIdle
            };

            string decisionLabel = eval.Decision switch
            {
                FuzzyDecision.Preemptive => Resources.Resource.SmartAutoDecisionPreemptive,
                FuzzyDecision.Balanced => Resources.Resource.SmartAutoDecisionBalanced,
                FuzzyDecision.Ramping => Resources.Resource.SmartAutoDecisionRamping,
                FuzzyDecision.SpikeDampen => Resources.Resource.SmartAutoDecisionSpikeDampen,
                FuzzyDecision.Active => Resources.Resource.SmartAutoDecisionActive,
                FuzzyDecision.Aggressive => Resources.Resource.SmartAutoDecisionAggressive,
                FuzzyDecision.MaxOverride => Resources.Resource.SmartAutoDecisionMaxOverride,
                _ => Resources.Resource.SmartAutoDecisionSilent
            };

            string loadReading = !hasLoad
                ? Resources.Resource.SmartAutoPowerUnavailable
                : (isPower ? $"{displayValue:F0}W" : $"{displayValue:F0}%");

            return new SmartAutoTelemetry(
                eval.ThermalLevel,
                eval.PowerLevel,
                $"{thermalLabel} ({maxTemp:F0}°C)",
                $"{powerLabel} ({loadReading})",
                decisionLabel);
        }

        private static FuzzyEvaluation EvaluateSugeno(float temp, float loadValue, bool isPower, bool hasLoad)
        {
            float muCold = TrapezoidLeft(temp, 42f, 56f);
            float muWarm = Triangle(temp, 45f, 62f, 76f);
            float muHot = Triangle(temp, 68f, 80f, 92f);
            float muCritical = TrapezoidRight(temp, 86f, 92f);

            float muIdle;
            float muLight;
            float muHeavy;
            if (!hasLoad)
            {
                muIdle = muCold;
                muLight = muWarm;
                muHeavy = Math.Max(muHot, muCritical);
            }
            else if (isPower)
            {
                muIdle = TrapezoidLeft(loadValue, 15f, 30f);
                muLight = Triangle(loadValue, 20f, 40f, 65f);
                muHeavy = TrapezoidRight(loadValue, 50f, 75f);
            }
            else
            {
                muIdle = TrapezoidLeft(loadValue, 15f, 30f);
                muLight = Triangle(loadValue, 20f, 50f, 75f);
                muHeavy = TrapezoidRight(loadValue, 60f, 85f);
            }

            float wColdIdle = muCold * muIdle;
            float wColdLight = muCold * muLight;
            float wColdHeavy = muCold * muHeavy;
            float wWarmIdle = muWarm * muIdle;
            float wWarmLight = muWarm * muLight;
            float wWarmHeavy = muWarm * muHeavy;
            float wHotIdle = muHot * muIdle;
            float wHotLight = muHot * muLight;
            float wHotHeavy = muHot * muHeavy;
            float wCritical = muCritical;

            float weightSum =
                wColdIdle + wColdLight + wColdHeavy +
                wWarmIdle + wWarmLight + wWarmHeavy +
                wHotIdle + wHotLight + wHotHeavy +
                wCritical;

            float targetPercent = weightSum > 0f
                ? (wColdIdle * OutputOff +
                   wColdLight * OutputSilent +
                   wColdHeavy * OutputPreemptive +
                   wWarmIdle * OutputSilent +
                   wWarmLight * OutputBalanced +
                   wWarmHeavy * OutputActive +
                   wHotIdle * OutputSpikeDampen +
                   wHotLight * OutputActive +
                   wHotHeavy * OutputAggressive +
                   wCritical * OutputMax) / weightSum
                : 0f;

            var thermalLevel = SmartAutoThermalLevel.Cold;
            float bestThermal = muCold;
            if (muWarm > bestThermal) { bestThermal = muWarm; thermalLevel = SmartAutoThermalLevel.Warm; }
            if (muHot > bestThermal) { bestThermal = muHot; thermalLevel = SmartAutoThermalLevel.Hot; }
            if (muCritical >= bestThermal && muCritical > 0f) { thermalLevel = SmartAutoThermalLevel.Critical; }

            var powerLevel = SmartAutoPowerLevel.Idle;
            float bestPower = muIdle;
            if (muLight > bestPower) { bestPower = muLight; powerLevel = SmartAutoPowerLevel.Light; }
            if (muHeavy > bestPower) { powerLevel = SmartAutoPowerLevel.Heavy; }

            var decision = FuzzyDecision.Silent;
            float bestRule = wColdIdle;
            if (wColdLight > bestRule) { bestRule = wColdLight; decision = FuzzyDecision.Silent; }
            if (wColdHeavy > bestRule) { bestRule = wColdHeavy; decision = FuzzyDecision.Preemptive; }
            if (wWarmIdle > bestRule) { bestRule = wWarmIdle; decision = FuzzyDecision.Silent; }
            if (wWarmLight > bestRule) { bestRule = wWarmLight; decision = FuzzyDecision.Balanced; }
            if (wWarmHeavy > bestRule) { bestRule = wWarmHeavy; decision = FuzzyDecision.Ramping; }
            if (wHotIdle > bestRule) { bestRule = wHotIdle; decision = FuzzyDecision.SpikeDampen; }
            if (wHotLight > bestRule) { bestRule = wHotLight; decision = FuzzyDecision.Active; }
            if (wHotHeavy > bestRule) { bestRule = wHotHeavy; decision = FuzzyDecision.Aggressive; }
            if (wCritical >= bestRule && wCritical > 0f) { decision = FuzzyDecision.MaxOverride; }

            return new FuzzyEvaluation(targetPercent, thermalLevel, powerLevel, decision);
        }

        // Machine Power Scaling: Maps a power reading from the configured idle-to-full-load range onto the
        // reference scale the memberships use, so a custom or power-mode-synced range shifts the thresholds.
        private static float ScalePower(float power, int idleW, int fullW)
        {
            float range = Math.Max(1, fullW - idleW);
            return ReferenceIdleW + (power - idleW) / range * (ReferenceFullW - ReferenceIdleW);
        }

        private static float ScaleCpuPower(float power, CustomFanCurveSettings settings) =>
            ScalePower(power, settings.SmartCpuIdlePowerW, PowerRangeSource.GetCpuFullPowerW(settings));

        private static float ScaleGpuPower(float power, CustomFanCurveSettings settings) =>
            ScalePower(power, settings.SmartGpuIdlePowerW, PowerRangeSource.GetGpuFullPowerW(settings));

        // Value is what the memberships evaluate (scaled power or utilization); DisplayValue is the raw reading.
        private static (float Value, bool IsPower, bool HasLoad, float DisplayValue) ResolveFanLoad(HardwareSensorSnapshot snapshot, bool isGpuFan, bool isSystemFan, CustomFanCurveSettings settings)
        {
            if (isGpuFan)
            {
                float gpuPower = snapshot[SensorItem.GpuPower];
                if (IsValid(gpuPower)) return (ScaleGpuPower(gpuPower, settings), true, true, gpuPower);

                float gpuUsage = snapshot[SensorItem.GpuUtilization];
                if (IsValid(gpuUsage)) return (gpuUsage, false, true, gpuUsage);

                return (0f, true, false, 0f);
            }

            if (isSystemFan)
            {
                return ResolveGlobalLoad(snapshot, settings);
            }

            float cpuPower = snapshot[SensorItem.CpuPower];
            if (IsValid(cpuPower)) return (ScaleCpuPower(cpuPower, settings), true, true, cpuPower);

            float cpuUsage = snapshot[SensorItem.CpuUtilization];
            if (IsValid(cpuUsage)) return (cpuUsage, false, true, cpuUsage);

            return (0f, true, false, 0f);
        }

        private static (float Value, bool IsPower, bool HasLoad, float DisplayValue) ResolveGlobalLoad(HardwareSensorSnapshot snapshot, CustomFanCurveSettings settings)
        {
            float cpuPower = snapshot[SensorItem.CpuPower];
            float gpuPower = snapshot[SensorItem.GpuPower];
            bool cpuValid = IsValid(cpuPower);
            bool gpuValid = IsValid(gpuPower);
            if (cpuValid || gpuValid)
            {
                float scaled = MaxValid(cpuValid ? ScaleCpuPower(cpuPower, settings) : -1f, gpuValid ? ScaleGpuPower(gpuPower, settings) : -1f);
                return (Math.Max(0f, scaled), true, true, MaxValid(cpuPower, gpuPower));
            }

            float maxUsage = MaxValid(snapshot[SensorItem.CpuUtilization], snapshot[SensorItem.GpuUtilization]);
            if (IsValid(maxUsage)) return (maxUsage, false, true, maxUsage);

            return (0f, true, false, 0f);
        }

        private static bool IsValid(float v) => !float.IsNaN(v) && v >= 0f;

        private static float MaxValid(float a, float b)
        {
            bool va = IsValid(a);
            bool vb = IsValid(b);
            if (va && vb) return Math.Max(a, b);
            if (va) return a;
            if (vb) return b;
            return -1f;
        }

        private static float TrapezoidLeft(float x, float a, float b)
        {
            if (x <= a) return 1f;
            if (x >= b) return 0f;
            return (b - x) / (b - a);
        }

        private static float TrapezoidRight(float x, float a, float b)
        {
            if (x <= a) return 0f;
            if (x >= b) return 1f;
            return (x - a) / (b - a);
        }

        private static float Triangle(float x, float a, float b, float c)
        {
            if (x <= a || x >= c) return 0f;
            if (x <= b) return (x - a) / (b - a);
            return (c - x) / (c - b);
        }
    }
}
