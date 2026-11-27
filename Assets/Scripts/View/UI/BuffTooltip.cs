using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.SmartFormat;
using UnityEngine.UI;

namespace AbyssTogether.View
{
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

        void Awake() => Subscribe();
        void OnDestroy() => Unsubscribe();

        public void Show(int attack, int defense)
        {
            this.attack = attack;
            this.defense = defense;
            localizedAttack.RefreshString();
            localizedDefense.RefreshString();
        }

        private void Subscribe()
        {
            localizedAttack.StringChanged += OnAttackChanged;
            localizedDefense.StringChanged += OnDefenseChanged;
            localizedAttack.RefreshString();
            localizedDefense.RefreshString();
        }

        private void Unsubscribe()
        {
            localizedAttack.StringChanged -= OnAttackChanged;
            localizedDefense.StringChanged -= OnDefenseChanged;
        }

        private void OnAttackChanged(string value) => attackText.text = value.FormatSmart(attack);
        private void OnDefenseChanged(string value) => defenseText.text = value.FormatSmart(defense);
    }
}
