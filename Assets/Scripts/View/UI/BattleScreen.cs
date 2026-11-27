using System;
using System.Collections;
using System.Collections.Generic;
using AbyssTogether.Keys;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class BattleScreen : MonoBehaviour
    {
        [SerializeField] private CanvasGroup nextTurn;
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private HandView hand;
        [SerializeField] private Button endTurnButton;
        [SerializeField] private List<CombatantView> members;
        [SerializeField] private List<CombatantView> enemies;

        public event Action EndTurnRequested;

        public HandView Hand => hand;
        public IReadOnlyList<CombatantView> Members => members;
        public IReadOnlyList<CombatantView> Enemies => enemies;

        public void Initialize(int level)
        {
            levelText.text = level.ToString();
            endTurnButton.onClick.AddListener(() => EndTurnRequested?.Invoke());
            endTurnButton.gameObject.SetActive(false);
            hand.Initialize(CanDrop, Highlight);
        }

        public void SetEndTurnActive(bool isActive) => endTurnButton.gameObject.SetActive(isActive);

        public IEnumerator ShowTurnBanner()
        {
            nextTurn.gameObject.SetActive(true);
            nextTurn.DOFade(1f, 0.2f);
            yield return new WaitForSeconds(1.5f);

            nextTurn.DOFade(0f, 0.2f)
                .OnComplete(() => nextTurn.gameObject.SetActive(false));
        }

        public void ShowBonus(int attack, int defense, int healerAttack)
        {
            members[(int)MemberKey.Healer].ShowBonus(healerAttack, 0);
            foreach (var member in members)
                member.ShowBonus(attack, defense);
        }

        public bool CanDrop(string targetType, IDropTarget dropTarget)
        {
            var target = dropTarget as CombatantView;
            if (target == null || target.IsDead) return false;
            var key = (TargetKey)Enum.Parse(typeof(TargetKey), targetType);
            var wantsEnemy = key == TargetKey.Monster || key == TargetKey.MonsterAll;
            return wantsEnemy == target.IsEnemy;
        }

        public void Highlight(string targetType, IDropTarget target, bool isActive)
        {
            if (!targetType.EndsWith("All"))
            {
                ((CombatantView)target).SetHighlight(isActive);
                return;
            }
            foreach (var view in targetType == nameof(TargetKey.CharacterAll) ? members : enemies)
                view.SetHighlight(isActive);
        }
    }
}
