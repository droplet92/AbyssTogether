using System;
using AbyssTogether.Keys;
using TMPro;
using UnityEngine;

namespace AbyssTogether.View
{
    public class LanguageWidget : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown dropdown;

        public event Action<LanguageKey> Changed;

        public void Show(LanguageKey value) => dropdown.SetValueWithoutNotify((int)value);

        public void SetLanguage(int value)
        {
            dropdown.SetValueWithoutNotify(value);
            Changed?.Invoke((LanguageKey)value);
        }
    }
}
