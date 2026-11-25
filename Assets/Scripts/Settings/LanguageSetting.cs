using TMPro;
using UnityEngine;

public class LanguageSetting : MonoBehaviour
{
    [SerializeField] TMP_Dropdown dropdown;


    void Awake()
    {
        dropdown.SetValueWithoutNotify((int)Settings.Instance.Language);
    }
    public void SetLanguage(int value)
    {
        dropdown.SetValueWithoutNotify(value);
        Settings.Instance.Language = (LanguageKey)value;
    }
}
