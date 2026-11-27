using System;
using AbyssTogether.Keys;
using TMPro;
using UnityEngine;

namespace AbyssTogether.View
{
    public class ResolutionWidget : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown dropdown;

        public event Action<ResolutionKey> Changed;

        void Awake()
        {
    #if UNITY_WEBGL
            enabled = false;
            dropdown.interactable = false;
    #endif
        }
        public void Show(ResolutionKey value) => dropdown.SetValueWithoutNotify((int)value);
        public void SetScreenResolution(int value)
        {
            dropdown.SetValueWithoutNotify(value);
            Changed?.Invoke((ResolutionKey)value);
        }
    }
}
