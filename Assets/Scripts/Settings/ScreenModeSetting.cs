using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class ScreenModeSetting : MonoBehaviour
{
    [SerializeField] private List<LocalizedString> optionStrings; 
    [SerializeField] TMP_Dropdown dropdown;


    void Awake()
    {
    #if UNITY_WEBGL
        enabled = false;
        dropdown.interactable = false;
    #else
        dropdown.SetValueWithoutNotify((int)Settings.Instance.ScreenMode);
    #endif
    }
    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        UpdateDropdownOptions();
    }
    void OnDisable()
    {
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }
    private void OnLocaleChanged(Locale locale)
    {
        UpdateDropdownOptions();
    }
    public void SetScreenMode(int value)
    {
        dropdown.SetValueWithoutNotify(value);
        Settings.Instance.ScreenMode = (ScreenModeKey)value;
    }
    private void UpdateDropdownOptions()
    {
        dropdown.options.Clear();

        for (int i = 0; i < optionStrings.Count; i++)
        {
            string localizedText = optionStrings[i].GetLocalizedString();
            dropdown.options.Add(new TMP_Dropdown.OptionData(localizedText));
        }
        dropdown.RefreshShownValue();
    }
}