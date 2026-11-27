using System;
using AbyssTogether.Keys;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class SettingsScreen : MonoBehaviour
    {
        public struct Values
        {
            public LanguageKey Language;
            public ScreenModeKey ScreenMode;
            public ResolutionKey Resolution;
            public float MasterVolume;
            public float BgmVolume;
            public float SfxVolume;
        }

        [SerializeField] private LanguageWidget languageSetting;
        [SerializeField] private ScreenModeWidget screenModeSetting;
        [SerializeField] private ResolutionWidget screenResolutionSetting;
        [SerializeField] private VolumeWidget volumeSettings;
        [SerializeField] private Button okButton;
        [SerializeField] private Button cancelButton;

        public event Action Opened;
        public event Action<LanguageKey> LanguageChanged;
        public event Action<ScreenModeKey> ScreenModeChanged;
        public event Action<ResolutionKey> ResolutionChanged;
        public event Action<float> MasterVolumeChanged;
        public event Action<float> BgmVolumeChanged;
        public event Action<float> SfxVolumeChanged;

        private Values shown;

        void Awake() => ConnectControls();
        void OnEnable() => Opened?.Invoke();

        public void Show(Values values)
        {
            shown = values;
            languageSetting.Show(values.Language);
            screenModeSetting.Show(values.ScreenMode);
            screenResolutionSetting.Show(values.Resolution);
            volumeSettings.Show(values.MasterVolume, values.BgmVolume, values.SfxVolume);
        }

        private void ConnectControls()
        {
            okButton.onClick.AddListener(Confirm);
            cancelButton.onClick.AddListener(Cancel);

            languageSetting.Changed += value => LanguageChanged?.Invoke(value);
            screenModeSetting.Changed += value => ScreenModeChanged?.Invoke(value);
            screenResolutionSetting.Changed += value => ResolutionChanged?.Invoke(value);
            volumeSettings.MasterChanged += value => MasterVolumeChanged?.Invoke(value);
            volumeSettings.BgmChanged += value => BgmVolumeChanged?.Invoke(value);
            volumeSettings.SfxChanged += value => SfxVolumeChanged?.Invoke(value);
        }

        private void Confirm() => gameObject.SetActive(false);
        public void Cancel()
        {
            Show(shown);
            RequestChange(shown);
            gameObject.SetActive(false);
        }

        private void RequestChange(Values values)
        {
            LanguageChanged?.Invoke(values.Language);
            ScreenModeChanged?.Invoke(values.ScreenMode);
            ResolutionChanged?.Invoke(values.Resolution);
            MasterVolumeChanged?.Invoke(values.MasterVolume);
            BgmVolumeChanged?.Invoke(values.BgmVolume);
            SfxVolumeChanged?.Invoke(values.SfxVolume);
        }
    }
}
