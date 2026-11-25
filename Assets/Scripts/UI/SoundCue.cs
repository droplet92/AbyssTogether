using UnityEngine;
using UnityEngine.EventSystems;

public class SoundCue : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
{
    public void OnPointerEnter(PointerEventData eventData)
    {
        AudioService.Instance.Play(SoundKey.Focus);
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        AudioService.Instance.Play(SoundKey.Click);
    }
}
