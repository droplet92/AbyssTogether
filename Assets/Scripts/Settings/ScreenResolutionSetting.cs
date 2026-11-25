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
        int value = GameSettings.ScreenResolution;
        SetScreenResolution(value);
    #endif
    }
    public void SetScreenResolution(int value)
    {
        var selection = (ResolutionKey)value;
        dropdown.value = value;

        GameSettings.ScreenResolution = value;

        switch (selection)
        {
            case ResolutionKey.nHD:
                Screen.SetResolution(640, 360, Screen.fullScreenMode);
                break;
            case ResolutionKey.SD:
                Screen.SetResolution(854, 480, Screen.fullScreenMode);
                break;
            case ResolutionKey.qHD:
                Screen.SetResolution(960, 540, Screen.fullScreenMode);
                break;
            case ResolutionKey.HD:
                Screen.SetResolution(1280, 720, Screen.fullScreenMode);
                break;
            case ResolutionKey.FWXGA:
                Screen.SetResolution(1366, 768, Screen.fullScreenMode);
                break;
            case ResolutionKey.HDPlus:
                Screen.SetResolution(1600, 900, Screen.fullScreenMode);
                break;
            case ResolutionKey.FullHD:
                Screen.SetResolution(1920, 1080, Screen.fullScreenMode);
                break;
            case ResolutionKey.WideQHD:
                Screen.SetResolution(2560, 1440, Screen.fullScreenMode);
                break;
            case ResolutionKey.UltraHD:
                Screen.SetResolution(3840, 2160, Screen.fullScreenMode);
                break;
            default:
                Debug.LogError("미구현 모드입니다.");
                break;
        }
    }
}