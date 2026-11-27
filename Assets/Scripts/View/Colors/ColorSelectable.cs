using System;
using AbyssTogether.Keys;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    [RequireComponent(typeof(Selectable))]
    public class ColorSelectable : MonoBehaviour
    {
        [Serializable]
        public struct State
        {
            public ColorKey color;
            [Range(0f, 1f)] public float alpha;

            public State(ColorKey color, float alpha)
            {
                this.color = color;
                this.alpha = alpha;
            }

            public Color Resolve(Color current)
                => color == ColorKey.None
                    ? current
                    : ColorService.Get(color, alpha);
        }

        [SerializeField] private State normal;
        [SerializeField] private State highlighted;
        [SerializeField] private State pressed;
        [SerializeField] private State selected;
        [SerializeField] private State disabled;

        public void Configure(State normal, State highlighted, State pressed, State selected, State disabled)
        {
            this.normal = normal;
            this.highlighted = highlighted;
            this.pressed = pressed;
            this.selected = selected;
            this.disabled = disabled;
            Apply();
        }

        void Awake() => Apply();

        void OnValidate() => Apply();

        private void Apply()
        {
            var selectable = GetComponent<Selectable>();
            var colors = selectable.colors;
            colors.normalColor = normal.Resolve(colors.normalColor);
            colors.highlightedColor = highlighted.Resolve(colors.highlightedColor);
            colors.pressedColor = pressed.Resolve(colors.pressedColor);
            colors.selectedColor = selected.Resolve(colors.selectedColor);
            colors.disabledColor = disabled.Resolve(colors.disabledColor);
            selectable.colors = colors;
        }
    }
}
