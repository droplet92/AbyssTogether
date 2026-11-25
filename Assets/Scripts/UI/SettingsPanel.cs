using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    [SerializeField] private LanguageSetting languageSetting;
    [SerializeField] private ScreenModeSetting screenModeSetting;
    [SerializeField] private ScreenResolutionSetting screenResolutionSetting;
    [SerializeField] private VolumeSettings volumeSettings;
    [SerializeField] private Button okButton;
    [SerializeField] private Button cancelButton;
        
    private LanguageKey language;
    private ScreenModeKey screenMode;
    private ResolutionKey screenResolution;
    private float masterVolume;
    private float bgmVolume;
    private float sfxVolume;

    void Awake()
    {
        okButton.onClick.AddListener(Confirm);
        cancelButton.onClick.AddListener(Cancel);
    }
    void OnEnable()
    {
        language = Settings.Instance.Language;
        screenMode = Settings.Instance.ScreenMode;
        screenResolution = Settings.Instance.Resolution;
        masterVolume = Settings.Instance.MasterVolume;
        bgmVolume = Settings.Instance.BgmVolume;
        sfxVolume = Settings.Instance.SfxVolume;
    }

    private void Confirm()
    {
        gameObject.SetActive(false);
    }
    public void Cancel()
    {
        languageSetting.SetLanguage((int)language);
        screenModeSetting.SetScreenMode((int)screenMode);
        screenResolutionSetting.SetScreenResolution((int)screenResolution);
        volumeSettings.SetMasterVolume(masterVolume);
        volumeSettings.SetBGMVolume(bgmVolume);
        volumeSettings.SetSFXVolume(sfxVolume);
        gameObject.SetActive(false);
    }
}
