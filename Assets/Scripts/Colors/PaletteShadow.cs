using UnityEngine;
using UnityEngine.UI;

public class PaletteShadow : MonoBehaviour
{
    [SerializeField] private Shadow effect;
    [SerializeField] private ColorKey color;
    [SerializeField, Range(0f, 1f)] private float alpha = 1f;

    public void Configure(Shadow effect, ColorKey color, float alpha)
    {
        this.effect = effect;
        this.color = color;
        this.alpha = alpha;
        Apply();
    }

    void Awake()
    {
        Apply();
    }

    void OnValidate()
    {
        Apply();
    }

    private void Apply()
    {
        if (effect == null || color == ColorKey.None) return;
        effect.effectColor = ColorService.Get(color, alpha);
    }
}
