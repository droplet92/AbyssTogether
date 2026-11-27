using AbyssTogether.Keys;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AbyssTogether.View
{
    public class SoundCue : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler
    {
        public void OnPointerEnter(PointerEventData eventData) => InterfaceSound.Play(SoundKey.Focus);
        public void OnPointerClick(PointerEventData eventData) => InterfaceSound.Play(SoundKey.Click);
    }
}
