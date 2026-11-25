using TMPro;
using UnityEngine;

public class ScreenResolutionSetting : MonoBehaviour
{
    public TMP_Dropdown dropdown;


    void Awake()
    {
    #if UNITY_WEBGL
        enabled = false;
        dropdown.interactable = false;
    #else
        dropdown.SetValueWithoutNotify((int)Settings.Instance.Resolution);
    #endif
    }
    public void SetScreenResolution(int value)
    {
        dropdown.SetValueWithoutNotify(value);
        Settings.Instance.Resolution = (ResolutionKey)value;
    }
}
