using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.SmartFormat;
using UnityEngine.UI;

public class BuffTooltip : MonoBehaviour
{
    public static readonly Vector3 Offset = new Vector3(225f, 135f, 0);

    [SerializeField] private Image frameImage;
    [SerializeField] private TMP_Text attackText;
    [SerializeField] private TMP_Text defenseText;
    [SerializeField] private LocalizedString localizedAttack;
    [SerializeField] private LocalizedString localizedDefense;

    private int attack = 0;
    private int defense = 0;

    void Awake()
    {
        localizedAttack.StringChanged += OnAttackChanged;
        localizedDefense.StringChanged += OnDefenseChanged;
        localizedAttack.RefreshString();
        localizedDefense.RefreshString();
    }
    void OnDestroy()
    {
        localizedAttack.StringChanged -= OnAttackChanged;
        localizedDefense.StringChanged -= OnDefenseChanged;
    }

    public void SetTooltipData(int atk, int dfs)
    {
        attack = atk;
        defense = dfs;
        localizedAttack.RefreshString();
        localizedDefense.RefreshString();
    }

    private void OnAttackChanged(string value)
    {
        attackText.text = value.FormatSmart(attack);
    }
    private void OnDefenseChanged(string value)
    {
        defenseText.text = value.FormatSmart(defense);
    }
}