using System;
using TMPro;
using UnityEngine;

public class ResolutionWidget : MonoBehaviour
{
    public TMP_Dropdown dropdown;

    public event Action<ResolutionKey> Changed;

    void Awake()
    {
    #if UNITY_WEBGL
        enabled = false;
        dropdown.interactable = false;
    #endif
    }
    public void Show(ResolutionKey value)
    {
        dropdown.SetValueWithoutNotify((int)value);
    }
    public void SetScreenResolution(int value)
    {
        dropdown.SetValueWithoutNotify(value);
        Changed?.Invoke((ResolutionKey)value);
    }
}
