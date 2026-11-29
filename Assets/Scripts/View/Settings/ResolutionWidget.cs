using System;
using AbyssTogether.Keys;
using TMPro;
using UnityEngine;

namespace AbyssTogether.View
{
    public class ResolutionWidget : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown dropdown;

        void Awake() => LockOnWebGL();

        public event Action<ResolutionKey> Changed;

        public void Show(ResolutionKey value) => dropdown.SetValueWithoutNotify((int)value);

        public void SetScreenResolution(int value)
        {
            dropdown.SetValueWithoutNotify(value);
            Changed?.Invoke((ResolutionKey)value);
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
