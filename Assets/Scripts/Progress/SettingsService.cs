using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class SettingsService : MonoBehaviour
{
    public static SettingsService Instance { get; private set; }

    [SerializeField] private AudioMixer audioMixer;

    public void Register()
    {
        if (Instance != null) throw new System.InvalidOperationException("SettingsService is already registered.");
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ApplyLanguage(LanguageKey language)
    {
        switch (language)
        {
            case LanguageKey.Korean:
                LoadLocale("ko-KR");
                break;
            case LanguageKey.English:
                LoadLocale("en-US");
                break;
            case LanguageKey.Japanese:
                LoadLocale("ja-JP");
                break;
            default:
                Debug.LogError("미구현 모드입니다.");
                break;
        }
    }

    public void ApplyScreenMode(ScreenModeKey mode)
    {
#if !UNITY_WEBGL
        switch (mode)
        {
            case ScreenModeKey.FullScreenWindow:
                Screen.fullScreenMode = FullScreenMode.FullScreenWindow;
                break;
            case ScreenModeKey.Window:
                Screen.fullScreenMode = FullScreenMode.Windowed;
                break;
            default:
                Debug.LogError("미구현 모드입니다.");
                break;
        }
#endif
    }

    public void ApplyResolution(ResolutionKey resolution)
    {
#if !UNITY_WEBGL
        switch (resolution)
        {
            case ResolutionKey.nHD:
                Screen.SetResolution(640, 360, Screen.fullScreenMode);
                break;
            case ResolutionKey.SD:
                Screen.SetResolution(854, 480, Screen.fullScreenMode);
                break;
            case ResolutionKey.qHD:
                Screen.SetResolution(960, 540, Screen.fullScreenMode);
                break;
            case ResolutionKey.HD:
                Screen.SetResolution(1280, 720, Screen.fullScreenMode);
                break;
            case ResolutionKey.FWXGA:
                Screen.SetResolution(1366, 768, Screen.fullScreenMode);
                break;
            case ResolutionKey.HDPlus:
                Screen.SetResolution(1600, 900, Screen.fullScreenMode);
                break;
            case ResolutionKey.FullHD:
                Screen.SetResolution(1920, 1080, Screen.fullScreenMode);
                break;
            case ResolutionKey.WideQHD:
                Screen.SetResolution(2560, 1440, Screen.fullScreenMode);
                break;
            case ResolutionKey.UltraHD:
                Screen.SetResolution(3840, 2160, Screen.fullScreenMode);
                break;
            default:
                Debug.LogError("미구현 모드입니다.");
                break;
        }
#endif
    }

    public void ApplyMasterVolume(float value) => SetVolume("MasterVolume", value);
    public void ApplyBgmVolume(float value) => SetVolume("BGMVolume", value);
    public void ApplySfxVolume(float value) => SetVolume("SFXVolume", value);

    private void SetVolume(string parameter, float value)
    {
        float clampedValue = Mathf.Max(value, 0.0001f);
        audioMixer.SetFloat(parameter, Mathf.Log10(clampedValue) * 20f);
    }

    private static void LoadLocale(string languageIdentifier)
    {
        var localeCode = new LocaleIdentifier(languageIdentifier);

        for (int i = 0; i < LocalizationSettings.AvailableLocales.Locales.Count; i++)
        {
            Locale aLocale = LocalizationSettings.AvailableLocales.Locales[i];
            if (aLocale.Identifier == localeCode)
                LocalizationSettings.SelectedLocale = aLocale;
        }
    }
}
