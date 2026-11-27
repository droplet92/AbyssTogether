using AbyssTogether.Keys;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    [RequireComponent(typeof(Graphic))]
    public class ColorFill : MonoBehaviour
    {
        [SerializeField] private ColorKey color;
        [SerializeField, Range(0f, 1f)] private float alpha = 1f;

        public void Configure(ColorKey color, float alpha)
        {
            this.color = color;
            this.alpha = alpha;
            Apply();
        }

        void Awake() => Apply();

        void OnValidate() => Apply();

        private void Apply()
        {
            if (color == ColorKey.None) return;
            GetComponent<Graphic>().color = ColorService.Get(color, alpha);
        }
    }
}
