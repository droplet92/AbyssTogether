using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

public class LanguageSetting : MonoBehaviour
{
    [SerializeField] TMP_Dropdown dropdown;


    void Awake()
    {
        var defaultLanguage = GameSettings.Language;
        SetLanguage(defaultLanguage);
    }
    public void SetLanguage(int value)
    {
        var selection = (LanguageKey)value;
        dropdown.value = value;

        GameSettings.Language = value;

        switch (selection)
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
    private void LoadLocale(string languageIdentifier)
    {
        var localeCode = new LocaleIdentifier(languageIdentifier);

        for(int i = 0; i < LocalizationSettings.AvailableLocales.Locales.Count; i++)
        {
            Locale aLocale = LocalizationSettings.AvailableLocales.Locales[i];
            LocaleIdentifier anIdentifier = aLocale.Identifier;

            if(anIdentifier == localeCode)
                LocalizationSettings.SelectedLocale = aLocale;
        }
    }
}