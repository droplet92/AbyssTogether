using System;
using System.Collections.Generic;
using AbyssTogether.Keys;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace AbyssTogether.View
{
    public class ScreenModeWidget : MonoBehaviour
    {
        [SerializeField] private List<LocalizedString> optionStrings;
        [SerializeField] private TMP_Dropdown dropdown;

        void Awake() => LockOnWebGL();
        void OnEnable() => StartTrackingLocale();
        void OnDisable() => StopTrackingLocale();

        public event Action<ScreenModeKey> Changed;

        public void Show(ScreenModeKey value) => dropdown.SetValueWithoutNotify((int)value);

        public void SetScreenMode(int value)
        {
            dropdown.SetValueWithoutNotify(value);
            Changed?.Invoke((ScreenModeKey)value);
        }

        private void StartTrackingLocale()
        {
            LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
            UpdateDropdownOptions();
        }

        private void StopTrackingLocale() => LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
        private void OnLocaleChanged(Locale locale) => UpdateDropdownOptions();

        private void UpdateDropdownOptions()
        {
            dropdown.options.Clear();
            foreach (var option in optionStrings)
                dropdown.options.Add(new TMP_Dropdown.OptionData(option.GetLocalizedString()));
            dropdown.RefreshShownValue();
        }

        // The browser owns the window size and mode, so these settings cannot apply there.
        private void LockOnWebGL()
        {
    #if UNITY_WEBGL
            enabled = false;
            dropdown.interactable = false;
    #endif
        }
    }
}
