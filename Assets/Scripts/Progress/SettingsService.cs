using System.Collections.Generic;
using System.Linq;
using AbyssTogether.Keys;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace AbyssTogether.Progress
{
    public class SettingsService : MonoBehaviour
    {
        public static SettingsService Instance { get; private set; }

        private static readonly Dictionary<LanguageKey, string> LocaleCodes = new Dictionary<LanguageKey, string>
        {
            { LanguageKey.Korean,   "ko-KR" },
            { LanguageKey.English,  "en-US" },
            { LanguageKey.Japanese, "ja-JP" },
        };

        private static readonly Dictionary<ScreenModeKey, FullScreenMode> FullScreenModes = new Dictionary<ScreenModeKey, FullScreenMode>
        {
            { ScreenModeKey.FullScreenWindow, FullScreenMode.FullScreenWindow },
            { ScreenModeKey.Window,           FullScreenMode.Windowed },
        };

        private static readonly Dictionary<ResolutionKey, Vector2Int> ResolutionSizes = new Dictionary<ResolutionKey, Vector2Int>
        {
            { ResolutionKey.nHD,     new Vector2Int(640, 360) },
            { ResolutionKey.SD,      new Vector2Int(854, 480) },
            { ResolutionKey.qHD,     new Vector2Int(960, 540) },
            { ResolutionKey.HD,      new Vector2Int(1280, 720) },
            { ResolutionKey.FWXGA,   new Vector2Int(1366, 768) },
            { ResolutionKey.HDPlus,  new Vector2Int(1600, 900) },
            { ResolutionKey.FullHD,  new Vector2Int(1920, 1080) },
            { ResolutionKey.WideQHD, new Vector2Int(2560, 1440) },
            { ResolutionKey.UltraHD, new Vector2Int(3840, 2160) },
        };

        [SerializeField] private AudioMixer audioMixer;

        public void Register()
        {
            if (Instance != null) throw new System.InvalidOperationException("SettingsService is already registered.");
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void ApplyLanguage(LanguageKey language)
        {
            if (LocaleCodes.TryGetValue(language, out var localeCode))
                LoadLocale(localeCode);
            else
                Debug.LogError($"Unsupported language: {language}");
        }

        public void ApplyScreenMode(ScreenModeKey mode)
        {
#if !UNITY_WEBGL
            if (FullScreenModes.TryGetValue(mode, out var fullScreenMode))
                Screen.fullScreenMode = fullScreenMode;
            else
                Debug.LogError($"Unsupported screen mode: {mode}");
#endif
        }

        public void ApplyResolution(ResolutionKey resolution)
        {
#if !UNITY_WEBGL
            if (ResolutionSizes.TryGetValue(resolution, out var size))
                Screen.SetResolution(size.x, size.y, Screen.fullScreenMode);
            else
                Debug.LogError($"Unsupported resolution: {resolution}");
#endif
        }

        public void ApplyMasterVolume(float value) => SetVolume("MasterVolume", value);
        public void ApplyBgmVolume(float value) => SetVolume("BGMVolume", value);
        public void ApplySfxVolume(float value) => SetVolume("SFXVolume", value);

        // The mixer works in decibels; a tiny floor keeps a muted slider away from log(0).
        private void SetVolume(string parameter, float value)
        {
            var clampedValue = Mathf.Max(value, 0.0001f);
            if (!audioMixer.SetFloat(parameter, Mathf.Log10(clampedValue) * 20f))
                Debug.LogError($"Audio mixer has no exposed parameter {parameter}");
        }

        private static void LoadLocale(string localeCode)
        {
            var identifier = new LocaleIdentifier(localeCode);
            var locale = LocalizationSettings.AvailableLocales.Locales.FirstOrDefault(l => l.Identifier == identifier);
            if (locale != null)
                LocalizationSettings.SelectedLocale = locale;
            else
                Debug.LogError($"Localization settings have no locale {localeCode}");
        }
    }
}
