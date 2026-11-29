using System;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class VolumeWidget : MonoBehaviour
    {
        [Header("Sliders")]
        [SerializeField] private Slider masterSlider;

        [SerializeField] private Slider bgmSlider;
        [SerializeField] private Slider sfxSlider;

        public event Action<float> MasterChanged;
        public event Action<float> BgmChanged;
        public event Action<float> SfxChanged;

        public void Show(float master, float bgm, float sfx)
        {
            masterSlider.SetValueWithoutNotify(master);
            bgmSlider.SetValueWithoutNotify(bgm);
            sfxSlider.SetValueWithoutNotify(sfx);
        }

        public void SetMasterVolume(float value)
        {
            masterSlider.SetValueWithoutNotify(value);
            MasterChanged?.Invoke(value);
        }

        public void SetBGMVolume(float value)
        {
            bgmSlider.SetValueWithoutNotify(value);
            BgmChanged?.Invoke(value);
        }

        public void SetSFXVolume(float value)
        {
            sfxSlider.SetValueWithoutNotify(value);
            SfxChanged?.Invoke(value);
        }
    }
}
