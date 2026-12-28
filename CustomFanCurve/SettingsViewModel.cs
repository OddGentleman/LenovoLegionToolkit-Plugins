using System;
using LenovoLegionToolkit.Lib;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;

namespace LenovoLegionToolkit.Plugin.CustomFanCurve
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        private readonly CustomFanCurveConfigManager _configManager;
        private readonly bool _defaultWriteRpmInHundreds;
        public bool ShowApplyToAllPowerModes { get; }

        public SettingsViewModel(CustomFanCurveConfigManager configManager, bool showApplyToAllPowerModes, bool defaultWriteRpmInHundreds)
        {
            _configManager = configManager;
            _defaultWriteRpmInHundreds = defaultWriteRpmInHundreds;
            ShowApplyToAllPowerModes = showApplyToAllPowerModes;
            var s = configManager.Settings;

            _applyToAllPowerModes = s.ApplyToAllPowerModes;
            _debugMode = s.DebugMode;
            _sensorIntervalMs = s.SensorIntervalMs;
            _calculationDelayMs = s.CalculationDelayMs;
            _isSmartAutoEnabled = s.IsSmartAutoEnabled;
            _smartSpikeFilterEnabled = s.SmartSpikeFilterEnabled;
            _curveSpikeFilterEnabled = s.CurveSpikeFilterEnabled;
            _smartHoldMinimumAtIdle = s.SmartHoldMinimumAtIdle;
            _syncFanLevel = s.SyncFanLevel;
            _ignoreZeroTemperature = s.IgnoreZeroTemperature;
            _alwaysWriteRpm = s.AlwaysWriteRpm;
            _writeRpmInHundreds = s.WriteRpmInHundreds;
            _minimumRpmChangeToApply = s.MinimumRpmChangeToApply;
            _minimumSpeedPercent = s.MinimumSpeedPercent;
            _spinUpBoostEnabled = s.SpinUpBoostEnabled;
            _spinUpBoostRpm = s.SpinUpBoostRpm;
            _spinUpBoostDurationMs = s.SpinUpBoostDurationMs;
            _forceRefreshOnModeSwitch = s.ForceRefreshOnModeSwitch;
            _modeSwitchRefreshCount = s.ModeSwitchRefreshCount;
            _modeSwitchRefreshDelayMs = s.ModeSwitchRefreshDelayMs;
            _forceRefreshOnEnable = s.ForceRefreshOnEnable;
            _clearCachedStateWhenLeavingCustomMode = s.ClearCachedStateWhenLeavingCustomMode;
            _uiUpdateIntervalMs = s.UiUpdateIntervalMs;
            
            _emaAlpha = s.EmaAlpha;
            _stepDownRateRpmPerSec = s.StepDownRateRpmPerSec;
            _stepDownSpamProtectionDelta = s.StepDownSpamProtectionDelta;
            _uiDebounceDelayMs = s.UiDebounceDelayMs;
            _safeMinTemp = s.SafeMinTemp;
            _safeMaxTemp = s.SafeMaxTemp;
            _criticalTemp = s.CriticalTemp;
            _smartSpikeIgnoreSeconds = s.SmartSpikeIgnoreSeconds;
            _smartRampUpRpmPerSec = s.SmartRampUpRpmPerSec;
            _smartUrgentRampUpRpmPerSec = s.SmartUrgentRampUpRpmPerSec;
            _smartUrgencyStartTemp = s.SmartUrgencyStartTemp;
            _smartUrgencyFullTemp = s.SmartUrgencyFullTemp;
            _smartDecreaseHoldSeconds = s.SmartDecreaseHoldSeconds;
            _smartRampDownRpmPerSec = s.SmartRampDownRpmPerSec;
            _smartSustainedWindowSeconds = s.SmartSustainedWindowSeconds;
            _smartSustainedTemp = s.SmartSustainedTemp;
            _smartSustainedHoldSeconds = s.SmartSustainedHoldSeconds;
            _smartSustainedRampDownRpmPerSec = s.SmartSustainedRampDownRpmPerSec;
            _smartSustainedRampUpRpmPerSec = s.SmartSustainedRampUpRpmPerSec;
            _smartCpuIdlePowerW = s.SmartCpuIdlePowerW;
            _smartCpuFullPowerW = s.SmartCpuFullPowerW;
            _smartGpuIdlePowerW = s.SmartGpuIdlePowerW;
            _smartGpuFullPowerW = s.SmartGpuFullPowerW;
            _syncPowerRangeWithPowerMode = s.SyncPowerRangeWithPowerMode;
            _criticalTempHoldSeconds = s.CriticalTempHoldSeconds;
            _smartAutoFormula = s.SmartAutoFormula;
            _enableClosedLoopTrim = s.EnableClosedLoopTrim;
            _trimDeadbandRpm = s.TrimDeadbandRpm;
            _trimMaxRpm = s.TrimMaxRpm;
            _trimSettleSeconds = s.TrimSettleSeconds;
            _safeMaxPercentAtMaxTemp = s.SafeMaxPercentAtMaxTemp;

            _enableAcousticOffset = s.EnableAcousticOffset;
            _acousticOffsetDeltaRpm = s.AcousticOffsetDeltaRpm;
            _acousticOffsetAddRpm = s.AcousticOffsetAddRpm;
            _hysteresisDeadzoneTemp = s.HysteresisDeadzoneTemp;
            _derivativeSpikeThreshold = s.DerivativeSpikeThreshold;
            _derivativeLookaheadSeconds = s.DerivativeLookaheadSeconds;

            _enablePredictiveEngine = s.EnablePredictiveEngine;
            _enableHysteresis = s.EnableHysteresis;
            _enableStepDownGlide = s.EnableStepDownGlide;
            _enableThermalSafetyNet = s.EnableThermalSafetyNet;
            _enableEma = s.EnableEma;
            
            _enableMinimumRpmChangeToApply = s.EnableMinimumRpmChangeToApply;
            ResetToDefaultsCommand = new RelayCommand(ResetToDefaults);
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        public void SaveAll()
        {
            _configManager.UpdateSettings(s =>
            {
                s.ApplyToAllPowerModes = _applyToAllPowerModes;
                s.DebugMode = _debugMode;
                s.SensorIntervalMs = _sensorIntervalMs;
                s.CalculationDelayMs = _calculationDelayMs;
                s.IsSmartAutoEnabled = _isSmartAutoEnabled;
                s.SmartSpikeFilterEnabled = _smartSpikeFilterEnabled;
                s.CurveSpikeFilterEnabled = _curveSpikeFilterEnabled;
                s.SmartHoldMinimumAtIdle = _smartHoldMinimumAtIdle;
                s.SyncFanLevel = _syncFanLevel;
                s.IgnoreZeroTemperature = _ignoreZeroTemperature;
                s.AlwaysWriteRpm = _alwaysWriteRpm;
                s.WriteRpmInHundreds = _writeRpmInHundreds;
                s.MinimumRpmChangeToApply = _minimumRpmChangeToApply;
                s.MinimumSpeedPercent = _minimumSpeedPercent;
                s.SpinUpBoostEnabled = _spinUpBoostEnabled;
                s.SpinUpBoostRpm = _spinUpBoostRpm;
                s.SpinUpBoostDurationMs = _spinUpBoostDurationMs;
                s.ForceRefreshOnModeSwitch = _forceRefreshOnModeSwitch;
                s.ModeSwitchRefreshCount = _modeSwitchRefreshCount;
                s.ModeSwitchRefreshDelayMs = _modeSwitchRefreshDelayMs;
                s.ForceRefreshOnEnable = _forceRefreshOnEnable;
                s.ClearCachedStateWhenLeavingCustomMode = _clearCachedStateWhenLeavingCustomMode;
                s.UiUpdateIntervalMs = _uiUpdateIntervalMs;

                s.EmaAlpha = _emaAlpha;
                s.StepDownRateRpmPerSec = _stepDownRateRpmPerSec;
                s.StepDownSpamProtectionDelta = _stepDownSpamProtectionDelta;
                s.UiDebounceDelayMs = _uiDebounceDelayMs;
                s.SafeMinTemp = _safeMinTemp;
                s.SafeMaxTemp = _safeMaxTemp;
                s.CriticalTemp = _criticalTemp;
                s.SafeMaxPercentAtMaxTemp = _safeMaxPercentAtMaxTemp;
                s.CriticalTempHoldSeconds = _criticalTempHoldSeconds;
                s.SmartAutoFormula = _smartAutoFormula;
                s.EnableClosedLoopTrim = _enableClosedLoopTrim;
                s.TrimDeadbandRpm = _trimDeadbandRpm;
                s.TrimMaxRpm = _trimMaxRpm;
                s.TrimSettleSeconds = _trimSettleSeconds;

                s.SmartSpikeIgnoreSeconds = _smartSpikeIgnoreSeconds;
                s.SmartRampUpRpmPerSec = _smartRampUpRpmPerSec;
                s.SmartUrgentRampUpRpmPerSec = _smartUrgentRampUpRpmPerSec;
                s.SmartUrgencyStartTemp = _smartUrgencyStartTemp;
                s.SmartUrgencyFullTemp = _smartUrgencyFullTemp;
                s.SmartDecreaseHoldSeconds = _smartDecreaseHoldSeconds;
                s.SmartRampDownRpmPerSec = _smartRampDownRpmPerSec;
                s.SmartSustainedWindowSeconds = _smartSustainedWindowSeconds;
                s.SmartSustainedTemp = _smartSustainedTemp;
                s.SmartSustainedHoldSeconds = _smartSustainedHoldSeconds;
                s.SmartSustainedRampDownRpmPerSec = _smartSustainedRampDownRpmPerSec;
                s.SmartSustainedRampUpRpmPerSec = _smartSustainedRampUpRpmPerSec;
                s.SmartCpuIdlePowerW = _smartCpuIdlePowerW;
                s.SmartCpuFullPowerW = _smartCpuFullPowerW;
                s.SmartGpuIdlePowerW = _smartGpuIdlePowerW;
                s.SmartGpuFullPowerW = _smartGpuFullPowerW;
                s.SyncPowerRangeWithPowerMode = _syncPowerRangeWithPowerMode;

                s.EnableAcousticOffset = _enableAcousticOffset;
                s.AcousticOffsetDeltaRpm = _acousticOffsetDeltaRpm;
                s.AcousticOffsetAddRpm = _acousticOffsetAddRpm;
                s.HysteresisDeadzoneTemp = _hysteresisDeadzoneTemp;
                s.DerivativeSpikeThreshold = _derivativeSpikeThreshold;
                s.DerivativeLookaheadSeconds = _derivativeLookaheadSeconds;

                s.EnablePredictiveEngine = _enablePredictiveEngine;
                s.EnableHysteresis = _enableHysteresis;
                s.EnableStepDownGlide = _enableStepDownGlide;
                s.EnableThermalSafetyNet = _enableThermalSafetyNet;
                s.EnableEma = _enableEma;

                s.EnableMinimumRpmChangeToApply = _enableMinimumRpmChangeToApply;
            });
        }

        private bool _applyToAllPowerModes;
        public bool ApplyToAllPowerModes
        {
            get => _applyToAllPowerModes;
            set
            {
                if (_applyToAllPowerModes != value)
                {
                    _applyToAllPowerModes = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _debugMode;
        public bool DebugMode
        {
            get => _debugMode;
            set
            {
                if (_debugMode != value)
                {
                    _debugMode = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _sensorIntervalMs;
        public int SensorIntervalMs
        {
            get => _sensorIntervalMs;
            set
            {
                if (_sensorIntervalMs != value)
                {
                    _sensorIntervalMs = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _calculationDelayMs;
        public int CalculationDelayMs
        {
            get => _calculationDelayMs;
            set
            {
                if (_calculationDelayMs != value)
                {
                    _calculationDelayMs = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _isSmartAutoEnabled;
        public bool IsSmartAutoEnabled
        {
            get => _isSmartAutoEnabled;
            set
            {
                if (_isSmartAutoEnabled != value)
                {
                    _isSmartAutoEnabled = value;
                    OnPropertyChanged();
                    OnSmartAutoModeChanged();
                }
            }
        }

        private bool _smartSpikeFilterEnabled;
        public bool SmartSpikeFilterEnabled
        {
            get => _smartSpikeFilterEnabled;
            set
            {
                if (_smartSpikeFilterEnabled != value)
                {
                    _smartSpikeFilterEnabled = value;
                    OnPropertyChanged();
                    OnSmartAutoModeChanged();
                }
            }
        }

        private bool _curveSpikeFilterEnabled;
        public bool CurveSpikeFilterEnabled
        {
            get => _curveSpikeFilterEnabled;
            set
            {
                if (_curveSpikeFilterEnabled != value)
                {
                    _curveSpikeFilterEnabled = value;
                    OnPropertyChanged();
                    OnSmartAutoModeChanged();
                }
            }
        }

        private bool _smartHoldMinimumAtIdle;
        public bool SmartHoldMinimumAtIdle
        {
            get => _smartHoldMinimumAtIdle;
            set
            {
                if (_smartHoldMinimumAtIdle != value)
                {
                    _smartHoldMinimumAtIdle = value;
                    OnPropertyChanged();
                    OnSmartAutoModeChanged();
                }
            }
        }

        // Settings that Smart Auto ignores are greyed out in the UI, with a note explaining why.
        // Hysteresis only exists in curve mode.
        public bool IsCurveOnlySettingsEnabled => !_isSmartAutoEnabled;
        // The spike filter replaces calculation throttling and step-down gliding, in whichever mode it is on.
        public bool IsCalcSchedulingIgnored => _isSmartAutoEnabled ? _smartSpikeFilterEnabled : _curveSpikeFilterEnabled;
        public bool IsCalcSchedulingEnabled => !IsCalcSchedulingIgnored;
        // The spike filter timings apply to whichever spike filter is on: Smart Auto's or the curve's.
        public bool IsSpikeFilterActive => IsCalcSchedulingIgnored;
        // Spin-up boost only fires from 0 RPM, which Smart Auto never writes while holding the minimum.
        public bool IsSpinUpIgnored => _isSmartAutoEnabled && _smartHoldMinimumAtIdle;
        public bool IsSpinUpEnabled => !IsSpinUpIgnored;

        private void OnSmartAutoModeChanged()
        {
            OnPropertyChanged(nameof(IsCurveOnlySettingsEnabled));
            OnPropertyChanged(nameof(IsManualCurveTuningEnabled));
            OnPropertyChanged(nameof(IsHysteresisDeadzoneEnabled));
            OnPropertyChanged(nameof(IsCalcSchedulingIgnored));
            OnPropertyChanged(nameof(IsCalcSchedulingEnabled));
            OnPropertyChanged(nameof(IsSpikeFilterActive));
            OnPropertyChanged(nameof(IsSpinUpIgnored));
            OnPropertyChanged(nameof(IsSpinUpEnabled));
        }

        private bool _syncFanLevel;
        public bool SyncFanLevel
        {
            get => _syncFanLevel;
            set
            {
                if (_syncFanLevel != value)
                {
                    _syncFanLevel = value;
                    OnPropertyChanged();
                }
            }
        }


        private bool _ignoreZeroTemperature;
        public bool IgnoreZeroTemperature
        {
            get => _ignoreZeroTemperature;
            set
            {
                if (_ignoreZeroTemperature != value)
                {
                    _ignoreZeroTemperature = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _alwaysWriteRpm;
        public bool AlwaysWriteRpm
        {
            get => _alwaysWriteRpm;
            set
            {
                if (_alwaysWriteRpm != value)
                {
                    _alwaysWriteRpm = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _writeRpmInHundreds;
        public bool WriteRpmInHundreds
        {
            get => _writeRpmInHundreds;
            set
            {
                if (_writeRpmInHundreds != value)
                {
                    _writeRpmInHundreds = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _minimumRpmChangeToApply;
        public int MinimumRpmChangeToApply
        {
            get => _minimumRpmChangeToApply;
            set
            {
                if (_minimumRpmChangeToApply != value)
                {
                    _minimumRpmChangeToApply = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _minimumSpeedPercent;
        public int MinimumSpeedPercent
        {
            get => _minimumSpeedPercent;
            set
            {
                int clamped = Math.Clamp(value, 0, 100);
                if (_minimumSpeedPercent != clamped)
                {
                    _minimumSpeedPercent = clamped;
                    OnPropertyChanged();
                }
            }
        }

        private bool _spinUpBoostEnabled;
        public bool SpinUpBoostEnabled
        {
            get => _spinUpBoostEnabled;
            set
            {
                if (_spinUpBoostEnabled != value)
                {
                    _spinUpBoostEnabled = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _spinUpBoostRpm;
        public int SpinUpBoostRpm
        {
            get => _spinUpBoostRpm;
            set
            {
                if (_spinUpBoostRpm != value)
                {
                    _spinUpBoostRpm = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _spinUpBoostDurationMs;
        public int SpinUpBoostDurationMs
        {
            get => _spinUpBoostDurationMs;
            set
            {
                if (_spinUpBoostDurationMs != value)
                {
                    _spinUpBoostDurationMs = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _forceRefreshOnModeSwitch;
        public bool ForceRefreshOnModeSwitch
        {
            get => _forceRefreshOnModeSwitch;
            set
            {
                if (_forceRefreshOnModeSwitch != value)
                {
                    _forceRefreshOnModeSwitch = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _modeSwitchRefreshCount;
        public int ModeSwitchRefreshCount
        {
            get => _modeSwitchRefreshCount;
            set
            {
                if (_modeSwitchRefreshCount != value)
                {
                    _modeSwitchRefreshCount = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _modeSwitchRefreshDelayMs;
        public int ModeSwitchRefreshDelayMs
        {
            get => _modeSwitchRefreshDelayMs;
            set
            {
                if (_modeSwitchRefreshDelayMs != value)
                {
                    _modeSwitchRefreshDelayMs = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _forceRefreshOnEnable;
        public bool ForceRefreshOnEnable
        {
            get => _forceRefreshOnEnable;
            set
            {
                if (_forceRefreshOnEnable != value)
                {
                    _forceRefreshOnEnable = value;
                    OnPropertyChanged();
                }
            }
        }

        private bool _clearCachedStateWhenLeavingCustomMode;
        public bool ClearCachedStateWhenLeavingCustomMode
        {
            get => _clearCachedStateWhenLeavingCustomMode;
            set
            {
                if (_clearCachedStateWhenLeavingCustomMode != value)
                {
                    _clearCachedStateWhenLeavingCustomMode = value;
                    OnPropertyChanged();
                }
            }
        }

        private int _uiUpdateIntervalMs;
        public int UiUpdateIntervalMs
        {
            get => _uiUpdateIntervalMs;
            set
            {
                if (_uiUpdateIntervalMs != value)
                {
                    _uiUpdateIntervalMs = value;
                    OnPropertyChanged();
                }
            }
        }

        private double _emaAlpha;
        public double EmaAlpha
        {
            get => _emaAlpha;
            set { var v = Math.Clamp(value, 0.0001, 1.0); if (Math.Abs(_emaAlpha - v) > 0.00001) { _emaAlpha = v; OnPropertyChanged(); } }
        }

        private int _stepDownRateRpmPerSec;
        public int StepDownRateRpmPerSec
        {
            get => _stepDownRateRpmPerSec;
            set { if (_stepDownRateRpmPerSec != value) { _stepDownRateRpmPerSec = value; OnPropertyChanged(); } }
        }

        private int _stepDownSpamProtectionDelta;
        public int StepDownSpamProtectionDelta
        {
            get => _stepDownSpamProtectionDelta;
            set { if (_stepDownSpamProtectionDelta != value) { _stepDownSpamProtectionDelta = value; OnPropertyChanged(); } }
        }

        private int _uiDebounceDelayMs;
        public int UiDebounceDelayMs
        {
            get => _uiDebounceDelayMs;
            set { if (_uiDebounceDelayMs != value) { _uiDebounceDelayMs = value; OnPropertyChanged(); } }
        }

        private int _safeMinTemp;
        public int SafeMinTemp
        {
            get => _safeMinTemp;
            set { if (_safeMinTemp != value) { _safeMinTemp = value; OnPropertyChanged(); } }
        }

        private int _safeMaxTemp;
        public int SafeMaxTemp
        {
            get => _safeMaxTemp;
            set { if (_safeMaxTemp != value) { _safeMaxTemp = value; OnPropertyChanged(); } }
        }

        private int _criticalTemp;
        public int CriticalTemp
        {
            get => _criticalTemp;
            set { if (_criticalTemp != value) { _criticalTemp = value; OnPropertyChanged(); } }
        }

        // Spike filter, sustained heat, Smart Auto power range and critical hold, previously editable only in the config file.
        private double _smartSpikeIgnoreSeconds;
        public double SmartSpikeIgnoreSeconds
        {
            get => _smartSpikeIgnoreSeconds;
            set { var v = Math.Max(0, value); if (Math.Abs(_smartSpikeIgnoreSeconds - v) > 0.0001) { _smartSpikeIgnoreSeconds = v; OnPropertyChanged(); } }
        }

        private int _smartRampUpRpmPerSec;
        public int SmartRampUpRpmPerSec
        {
            get => _smartRampUpRpmPerSec;
            set { var v = Math.Max(0, value); if (_smartRampUpRpmPerSec != v) { _smartRampUpRpmPerSec = v; OnPropertyChanged(); } }
        }

        private int _smartUrgentRampUpRpmPerSec;
        public int SmartUrgentRampUpRpmPerSec
        {
            get => _smartUrgentRampUpRpmPerSec;
            set { var v = Math.Max(0, value); if (_smartUrgentRampUpRpmPerSec != v) { _smartUrgentRampUpRpmPerSec = v; OnPropertyChanged(); } }
        }

        private int _smartUrgencyStartTemp;
        public int SmartUrgencyStartTemp
        {
            get => _smartUrgencyStartTemp;
            set { var v = Math.Max(0, value); if (_smartUrgencyStartTemp != v) { _smartUrgencyStartTemp = v; OnPropertyChanged(); } }
        }

        private int _smartUrgencyFullTemp;
        public int SmartUrgencyFullTemp
        {
            get => _smartUrgencyFullTemp;
            set { var v = Math.Max(0, value); if (_smartUrgencyFullTemp != v) { _smartUrgencyFullTemp = v; OnPropertyChanged(); } }
        }

        private double _smartDecreaseHoldSeconds;
        public double SmartDecreaseHoldSeconds
        {
            get => _smartDecreaseHoldSeconds;
            set { var v = Math.Max(0, value); if (Math.Abs(_smartDecreaseHoldSeconds - v) > 0.0001) { _smartDecreaseHoldSeconds = v; OnPropertyChanged(); } }
        }

        private int _smartRampDownRpmPerSec;
        public int SmartRampDownRpmPerSec
        {
            get => _smartRampDownRpmPerSec;
            set { var v = Math.Max(0, value); if (_smartRampDownRpmPerSec != v) { _smartRampDownRpmPerSec = v; OnPropertyChanged(); } }
        }

        private double _smartSustainedWindowSeconds;
        public double SmartSustainedWindowSeconds
        {
            get => _smartSustainedWindowSeconds;
            set { var v = Math.Max(0, value); if (Math.Abs(_smartSustainedWindowSeconds - v) > 0.0001) { _smartSustainedWindowSeconds = v; OnPropertyChanged(); } }
        }

        private int _smartSustainedTemp;
        public int SmartSustainedTemp
        {
            get => _smartSustainedTemp;
            set { var v = Math.Max(0, value); if (_smartSustainedTemp != v) { _smartSustainedTemp = v; OnPropertyChanged(); } }
        }

        private double _smartSustainedHoldSeconds;
        public double SmartSustainedHoldSeconds
        {
            get => _smartSustainedHoldSeconds;
            set { var v = Math.Max(0, value); if (Math.Abs(_smartSustainedHoldSeconds - v) > 0.0001) { _smartSustainedHoldSeconds = v; OnPropertyChanged(); } }
        }

        private int _smartSustainedRampDownRpmPerSec;
        public int SmartSustainedRampDownRpmPerSec
        {
            get => _smartSustainedRampDownRpmPerSec;
            set { var v = Math.Max(0, value); if (_smartSustainedRampDownRpmPerSec != v) { _smartSustainedRampDownRpmPerSec = v; OnPropertyChanged(); } }
        }

        private int _smartSustainedRampUpRpmPerSec;
        public int SmartSustainedRampUpRpmPerSec
        {
            get => _smartSustainedRampUpRpmPerSec;
            set { var v = Math.Max(0, value); if (_smartSustainedRampUpRpmPerSec != v) { _smartSustainedRampUpRpmPerSec = v; OnPropertyChanged(); } }
        }

        private int _smartCpuIdlePowerW;
        public int SmartCpuIdlePowerW
        {
            get => _smartCpuIdlePowerW;
            set { var v = Math.Max(0, value); if (_smartCpuIdlePowerW != v) { _smartCpuIdlePowerW = v; OnPropertyChanged(); } }
        }

        private int _smartCpuFullPowerW;
        public int SmartCpuFullPowerW
        {
            get => _smartCpuFullPowerW;
            set { var v = Math.Max(0, value); if (_smartCpuFullPowerW != v) { _smartCpuFullPowerW = v; OnPropertyChanged(); } }
        }

        private int _smartGpuIdlePowerW;
        public int SmartGpuIdlePowerW
        {
            get => _smartGpuIdlePowerW;
            set { var v = Math.Max(0, value); if (_smartGpuIdlePowerW != v) { _smartGpuIdlePowerW = v; OnPropertyChanged(); } }
        }

        private int _smartGpuFullPowerW;
        public int SmartGpuFullPowerW
        {
            get => _smartGpuFullPowerW;
            set { var v = Math.Max(0, value); if (_smartGpuFullPowerW != v) { _smartGpuFullPowerW = v; OnPropertyChanged(); } }
        }

        private bool _syncPowerRangeWithPowerMode;
        public bool SyncPowerRangeWithPowerMode
        {
            get => _syncPowerRangeWithPowerMode;
            set
            {
                if (_syncPowerRangeWithPowerMode != value)
                {
                    _syncPowerRangeWithPowerMode = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsPowerRangeManual));
                    OnPropertyChanged(nameof(PowerModePowerRangeText));
                }
            }
        }

        // The full-load fields are greyed out while they follow the power mode.
        public bool IsPowerRangeManual => !_syncPowerRangeWithPowerMode;

        public string PowerModePowerRangeText
        {
            get
            {
                PowerRangeSource.EnsureFirmwareDefaultsLoaded();
                var current = PowerRangeSource.CurrentMode;
                var lines = new System.Collections.Generic.List<string>();
                foreach (var mode in new[] { PowerModeState.Quiet, PowerModeState.Balance, PowerModeState.Performance, PowerModeState.Extreme, PowerModeState.GodMode })
                {
                    var limits = PowerRangeSource.GetLimits(mode);
                    if (!limits.HasAny) continue;
                    string name = mode == PowerModeState.GodMode ? Resources.Resource.SyncPowerRangeCustomMode : mode.ToString();
                    string cpu = limits.CpuFullW is { } c ? $"{c} W" : "–";
                    string gpu = limits.GpuFullW is { } g ? $"{g} W ({limits.GpuTgpW} + {limits.GpuBoostW ?? 0})" : "–";
                    lines.Add((mode == current ? "▶ " : "   ") + string.Format(Resources.Resource.SyncPowerRangeValues, name, cpu, gpu));
                }

                return lines.Count == 0 ? Resources.Resource.SyncPowerRangeUnavailable : string.Join("\n", lines);
            }
        }

        private SmartAutoFormula _smartAutoFormula;
        public int SmartAutoFormulaIndex
        {
            get => (int)_smartAutoFormula;
            set { var v = (SmartAutoFormula)Math.Clamp(value, 0, 1); if (_smartAutoFormula != v) { _smartAutoFormula = v; OnPropertyChanged(); } }
        }

        private bool _enableClosedLoopTrim;
        public bool EnableClosedLoopTrim
        {
            get => _enableClosedLoopTrim;
            set { if (_enableClosedLoopTrim != value) { _enableClosedLoopTrim = value; OnPropertyChanged(); } }
        }

        private int _trimDeadbandRpm;
        public int TrimDeadbandRpm
        {
            get => _trimDeadbandRpm;
            set { var v = Math.Max(50, value); if (_trimDeadbandRpm != v) { _trimDeadbandRpm = v; OnPropertyChanged(); } }
        }

        private int _trimMaxRpm;
        public int TrimMaxRpm
        {
            get => _trimMaxRpm;
            set { var v = Math.Max(0, value); if (_trimMaxRpm != v) { _trimMaxRpm = v; OnPropertyChanged(); } }
        }

        private double _trimSettleSeconds;
        public double TrimSettleSeconds
        {
            get => _trimSettleSeconds;
            set { var v = Math.Max(1, value); if (Math.Abs(_trimSettleSeconds - v) > 0.0001) { _trimSettleSeconds = v; OnPropertyChanged(); } }
        }

        private double _criticalTempHoldSeconds;
        public double CriticalTempHoldSeconds
        {
            get => _criticalTempHoldSeconds;
            set { var v = Math.Max(0, value); if (Math.Abs(_criticalTempHoldSeconds - v) > 0.0001) { _criticalTempHoldSeconds = v; OnPropertyChanged(); } }
        }

        private int _safeMaxPercentAtMaxTemp;
        public int SafeMaxPercentAtMaxTemp
        {
            get => _safeMaxPercentAtMaxTemp;
            set
            {
                int clamped = Math.Clamp(value, 0, 100);
                if (_safeMaxPercentAtMaxTemp != clamped)
                {
                    _safeMaxPercentAtMaxTemp = clamped;
                    OnPropertyChanged();
                }
            }
        }

        private bool _enableAcousticOffset;
        public bool EnableAcousticOffset
        {
            get => _enableAcousticOffset;
            set { if (_enableAcousticOffset != value) { _enableAcousticOffset = value; OnPropertyChanged(); } }
        }

        private int _acousticOffsetDeltaRpm;
        public int AcousticOffsetDeltaRpm
        {
            get => _acousticOffsetDeltaRpm;
            set { var v = Math.Max(0, value); if (_acousticOffsetDeltaRpm != v) { _acousticOffsetDeltaRpm = v; OnPropertyChanged(); } }
        }

        private int _acousticOffsetAddRpm;
        public int AcousticOffsetAddRpm
        {
            get => _acousticOffsetAddRpm;
            set { var v = Math.Max(0, value); if (_acousticOffsetAddRpm != v) { _acousticOffsetAddRpm = v; OnPropertyChanged(); } }
        }

        private int _hysteresisDeadzoneTemp;
        public int HysteresisDeadzoneTemp
        {
            get => _hysteresisDeadzoneTemp;
            set { var v = Math.Max(0, value); if (_hysteresisDeadzoneTemp != v) { _hysteresisDeadzoneTemp = v; OnPropertyChanged(); } }
        }

        private int _derivativeSpikeThreshold;
        public int DerivativeSpikeThreshold
        {
            get => _derivativeSpikeThreshold;
            set { var v = Math.Max(0, value); if (_derivativeSpikeThreshold != v) { _derivativeSpikeThreshold = v; OnPropertyChanged(); } }
        }

        private int _derivativeLookaheadSeconds;
        public int DerivativeLookaheadSeconds
        {
            get => _derivativeLookaheadSeconds;
            set { var v = Math.Max(0, value); if (_derivativeLookaheadSeconds != v) { _derivativeLookaheadSeconds = v; OnPropertyChanged(); } }
        }

        private bool _enablePredictiveEngine;
        public bool EnablePredictiveEngine
        {
            get => _enablePredictiveEngine;
            set { if (_enablePredictiveEngine != value) { _enablePredictiveEngine = value; OnPropertyChanged(); } }
        }

        public bool IsManualCurveTuningEnabled => !IsSmartAutoEnabled;
        public bool IsHysteresisDeadzoneEnabled => !IsSmartAutoEnabled && EnableHysteresis;

        private bool _enableHysteresis;
        public bool EnableHysteresis
        {
            get => _enableHysteresis;
            set
            {
                if (_enableHysteresis != value)
                {
                    _enableHysteresis = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsHysteresisDeadzoneEnabled));
                }
            }
        }

        private bool _enableStepDownGlide;
        public bool EnableStepDownGlide
        {
            get => _enableStepDownGlide;
            set { if (_enableStepDownGlide != value) { _enableStepDownGlide = value; OnPropertyChanged(); } }
        }

        private bool _enableThermalSafetyNet;
        public bool EnableThermalSafetyNet
        {
            get => _enableThermalSafetyNet;
            set { if (_enableThermalSafetyNet != value) { _enableThermalSafetyNet = value; OnPropertyChanged(); } }
        }

        private bool _enableEma;
        public bool EnableEma
        {
            get => _enableEma;
            set { if (_enableEma != value) { _enableEma = value; OnPropertyChanged(); } }
        }

        private bool _enableMinimumRpmChangeToApply;
        public bool EnableMinimumRpmChangeToApply
        {
            get => _enableMinimumRpmChangeToApply;
            set { if (_enableMinimumRpmChangeToApply != value) { _enableMinimumRpmChangeToApply = value; OnPropertyChanged(); } }
        }

        public ICommand ResetToDefaultsCommand { get; }

        public void ResetToDefaults()
        {
            var defaultSettings = new CustomFanCurveSettings();

            ApplyToAllPowerModes = defaultSettings.ApplyToAllPowerModes;
            DebugMode = defaultSettings.DebugMode;
            SensorIntervalMs = defaultSettings.SensorIntervalMs;
            CalculationDelayMs = defaultSettings.CalculationDelayMs;
            IsSmartAutoEnabled = defaultSettings.IsSmartAutoEnabled;
            SmartSpikeFilterEnabled = defaultSettings.SmartSpikeFilterEnabled;
            CurveSpikeFilterEnabled = defaultSettings.CurveSpikeFilterEnabled;
            SmartHoldMinimumAtIdle = defaultSettings.SmartHoldMinimumAtIdle;
            SyncFanLevel = defaultSettings.SyncFanLevel;
            IgnoreZeroTemperature = defaultSettings.IgnoreZeroTemperature;
            AlwaysWriteRpm = defaultSettings.AlwaysWriteRpm;
            WriteRpmInHundreds = _defaultWriteRpmInHundreds;
            MinimumRpmChangeToApply = defaultSettings.MinimumRpmChangeToApply;
            MinimumSpeedPercent = defaultSettings.MinimumSpeedPercent;
            SpinUpBoostEnabled = defaultSettings.SpinUpBoostEnabled;
            SpinUpBoostRpm = defaultSettings.SpinUpBoostRpm;
            SpinUpBoostDurationMs = defaultSettings.SpinUpBoostDurationMs;
            ForceRefreshOnModeSwitch = defaultSettings.ForceRefreshOnModeSwitch;
            ModeSwitchRefreshCount = defaultSettings.ModeSwitchRefreshCount;
            ModeSwitchRefreshDelayMs = defaultSettings.ModeSwitchRefreshDelayMs;
            ForceRefreshOnEnable = defaultSettings.ForceRefreshOnEnable;
            ClearCachedStateWhenLeavingCustomMode = defaultSettings.ClearCachedStateWhenLeavingCustomMode;
            UiUpdateIntervalMs = defaultSettings.UiUpdateIntervalMs;
            
            EmaAlpha = defaultSettings.EmaAlpha;
            StepDownRateRpmPerSec = defaultSettings.StepDownRateRpmPerSec;
            StepDownSpamProtectionDelta = defaultSettings.StepDownSpamProtectionDelta;
            UiDebounceDelayMs = defaultSettings.UiDebounceDelayMs;
            SafeMinTemp = defaultSettings.SafeMinTemp;
            SafeMaxTemp = defaultSettings.SafeMaxTemp;
            CriticalTemp = defaultSettings.CriticalTemp;
            SmartSpikeIgnoreSeconds = defaultSettings.SmartSpikeIgnoreSeconds;
            SmartRampUpRpmPerSec = defaultSettings.SmartRampUpRpmPerSec;
            SmartUrgentRampUpRpmPerSec = defaultSettings.SmartUrgentRampUpRpmPerSec;
            SmartUrgencyStartTemp = defaultSettings.SmartUrgencyStartTemp;
            SmartUrgencyFullTemp = defaultSettings.SmartUrgencyFullTemp;
            SmartDecreaseHoldSeconds = defaultSettings.SmartDecreaseHoldSeconds;
            SmartRampDownRpmPerSec = defaultSettings.SmartRampDownRpmPerSec;
            SmartSustainedWindowSeconds = defaultSettings.SmartSustainedWindowSeconds;
            SmartSustainedTemp = defaultSettings.SmartSustainedTemp;
            SmartSustainedHoldSeconds = defaultSettings.SmartSustainedHoldSeconds;
            SmartSustainedRampDownRpmPerSec = defaultSettings.SmartSustainedRampDownRpmPerSec;
            SmartSustainedRampUpRpmPerSec = defaultSettings.SmartSustainedRampUpRpmPerSec;
            SmartCpuIdlePowerW = defaultSettings.SmartCpuIdlePowerW;
            SmartCpuFullPowerW = defaultSettings.SmartCpuFullPowerW;
            SmartGpuIdlePowerW = defaultSettings.SmartGpuIdlePowerW;
            SmartGpuFullPowerW = defaultSettings.SmartGpuFullPowerW;
            SyncPowerRangeWithPowerMode = defaultSettings.SyncPowerRangeWithPowerMode;
            CriticalTempHoldSeconds = defaultSettings.CriticalTempHoldSeconds;
            SmartAutoFormulaIndex = (int)defaultSettings.SmartAutoFormula;
            EnableClosedLoopTrim = defaultSettings.EnableClosedLoopTrim;
            TrimDeadbandRpm = defaultSettings.TrimDeadbandRpm;
            TrimMaxRpm = defaultSettings.TrimMaxRpm;
            TrimSettleSeconds = defaultSettings.TrimSettleSeconds;
            SafeMaxPercentAtMaxTemp = defaultSettings.SafeMaxPercentAtMaxTemp;

            EnableAcousticOffset = defaultSettings.EnableAcousticOffset;
            AcousticOffsetDeltaRpm = defaultSettings.AcousticOffsetDeltaRpm;
            AcousticOffsetAddRpm = defaultSettings.AcousticOffsetAddRpm;
            HysteresisDeadzoneTemp = defaultSettings.HysteresisDeadzoneTemp;
            DerivativeSpikeThreshold = defaultSettings.DerivativeSpikeThreshold;
            DerivativeLookaheadSeconds = defaultSettings.DerivativeLookaheadSeconds;

            EnablePredictiveEngine = defaultSettings.EnablePredictiveEngine;
            EnableHysteresis = defaultSettings.EnableHysteresis;
            EnableStepDownGlide = defaultSettings.EnableStepDownGlide;
            EnableThermalSafetyNet = defaultSettings.EnableThermalSafetyNet;
            EnableEma = defaultSettings.EnableEma;

            EnableMinimumRpmChangeToApply = defaultSettings.EnableMinimumRpmChangeToApply;
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
