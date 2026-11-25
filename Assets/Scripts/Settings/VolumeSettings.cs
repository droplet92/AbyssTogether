using UnityEngine;
using UnityEngine.UI;

public class VolumeSettings : MonoBehaviour
{
    [Header("Sliders")]
    [SerializeField] private Slider masterSlider;
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    void Awake()
    {
        masterSlider.SetValueWithoutNotify(Settings.Instance.MasterVolume);
        bgmSlider.SetValueWithoutNotify(Settings.Instance.BgmVolume);
        sfxSlider.SetValueWithoutNotify(Settings.Instance.SfxVolume);
    }

    public void SetMasterVolume(float value)
    {
        masterSlider.SetValueWithoutNotify(value);
        Settings.Instance.MasterVolume = value;
    }

    public void SetBGMVolume(float value)
    {
        bgmSlider.SetValueWithoutNotify(value);
        Settings.Instance.BgmVolume = value;
    }

    public void SetSFXVolume(float value)
    {
        sfxSlider.SetValueWithoutNotify(value);
        Settings.Instance.SfxVolume = value;
    }
}
