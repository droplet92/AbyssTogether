using AbyssTogether.Keys;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class CombatantView : MonoBehaviour, IDropTarget
    {
        [SerializeField] private Image body;
        [SerializeField] private GameObject bodyHighlight;
        [SerializeField] private HealthBarWidget healthBar;
        [SerializeField] private TMP_Text hpDiff;
        [SerializeField] private BuffBadgeWidget buffs;
        [SerializeField, Optional] private Image nextAction;
        [SerializeField] private bool isEnemy;

        void Awake() => healthBar.SetDeathCheck(() => IsDead);

        public bool IsEnemy => isEnemy;
        public int CurrentHealth { get; private set; }
        public int Attack { get; private set; }
        public int Defense { get; private set; }
        public bool IsDead => CurrentHealth <= 0;

        public void ShowMember(int health, int maxHealth, int attack, int defense)
        {
            buffs.Initialize(new Vector3(0, 200f));
            CurrentHealth = health;
            Attack = attack;
            Defense = defense;

            if (IsDead)
                gameObject.SetActive(false);
            else
                healthBar.SetHealth(health, maxHealth);
        }

        public void ShowEnemy(Sprite bodySprite, Sprite highlightSprite, Sprite nextActionIcon, int health, int attack, int defense)
        {
            buffs.Initialize(Vector3.zero);
            CurrentHealth = health;
            Attack = attack;
            Defense = defense;

            body.sprite = bodySprite;
            bodyHighlight.GetComponent<Image>().sprite = highlightSprite;
            nextAction.sprite = nextActionIcon;
            healthBar.Initialize(health);
        }

        public void SetHighlight(bool isActive)
        {
            if (IsDead) return;
            bodyHighlight.SetActive(isActive);
        }

        public void ShowHealth(int delta, int health, int maxHealth)
        {
            CurrentHealth = health;
            healthBar.SetHealth(health, maxHealth);

            if (delta < 0)
                transform.DOShakePosition(0.5f, 10f, 100);

            PopUpHealthDelta(delta);
        }

        public void ShowAttack(int delta, int attack)
        {
            Attack = attack;
            buffs.ApplyChange(delta, 0);
        }

        public void ShowDefense(int delta, int defense)
        {
            Defense = defense;
            buffs.ApplyChange(0, delta);
        }

        public void ShowBonus(int attack, int defense) => buffs.ApplyChange(attack, defense);
        public void ShowNextAction(Sprite icon) => nextAction.sprite = icon;

        public void AnimateAttack()
        {
            if (IsDead) return;
            body.GetComponent<RectTransform>()
                .DOPunchAnchorPos(new Vector2(isEnemy ? -100f : 100f, 0), 0.5f, 6)
                .SetEase(Ease.InExpo);
        }

        public void AnimateSpell()
        {
            if (IsDead) return;
            transform.DOJump(transform.position, 10f, 3, 0.5f)
                .SetEase(Ease.InQuad);
        }

        public void AnimateHit()
        {
            if (IsDead) return;
            body.GetComponent<RectTransform>()
                .DOPunchAnchorPos(new Vector2(isEnemy ? 60f : -60f, 0), 0.5f, 5)
                .SetEase(Ease.InQuart);
        }

        private void PopUpHealthDelta(int delta)
        {
            hpDiff.text = delta.ToString();
            hpDiff.color = GetHpDiffColor(delta);
            hpDiff.gameObject.SetActive(true);

            var startY = hpDiff.transform.localPosition.y;
            DOTween.Sequence()
                .Join(hpDiff.transform.DOLocalMoveY(startY + 30f, 0.5f))
                .Join(hpDiff.DOFade(0, 0.5f))
                .OnComplete(() =>
                {
                    hpDiff.transform.DOLocalMoveY(startY, 0);
                    hpDiff.gameObject.SetActive(false);
                });
        }

        private Color32 GetHpDiffColor(int delta)
        {
            if (delta < 0) return ColorService.Get(ColorKey.StatusDamage);
            if (delta > 0) return ColorService.Get(ColorKey.StatusHeal);
            return ColorService.Get(ColorKey.TextPrimary);
        }
    }
}
