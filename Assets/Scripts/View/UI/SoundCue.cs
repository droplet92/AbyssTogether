using UnityEngine;
using UnityEngine.EventSystems;

public class SoundCue : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        InterfaceSound.Play(SoundKey.Focus);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        InterfaceSound.Play(SoundKey.Click);
    }
}
