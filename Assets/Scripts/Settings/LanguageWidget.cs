using System;
using TMPro;
using UnityEngine;

public class LanguageWidget : MonoBehaviour
{
    [SerializeField] TMP_Dropdown dropdown;

    public event Action<LanguageKey> Changed;

    public void Show(LanguageKey value)
    {
        dropdown.SetValueWithoutNotify((int)value);
    }
    public void SetLanguage(int value)
    {
        dropdown.SetValueWithoutNotify(value);
        Changed?.Invoke((LanguageKey)value);
    }
}
