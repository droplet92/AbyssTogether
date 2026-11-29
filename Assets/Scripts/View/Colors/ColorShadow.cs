using AbyssTogether.Keys;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class ColorShadow : MonoBehaviour
    {
        [SerializeField] private Shadow effect;
        [SerializeField] private ColorKey color;
        [SerializeField, Range(0f, 1f)] private float alpha = 1f;

        void Awake() => Apply();

        void OnValidate() => Apply();

        public void Configure(Shadow effect, ColorKey color, float alpha)
        {
            this.effect = effect;
            this.color = color;
            this.alpha = alpha;
            Apply();
        }

        private void Apply()
        {
            if (effect == null || color == ColorKey.None) return;
            effect.effectColor = ColorService.Get(color, alpha);
        }
    }
}
