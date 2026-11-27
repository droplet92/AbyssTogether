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

        public bool CanDrop(TargetKey targetKey, IDropTarget dropTarget)
        {
            var view = dropTarget as CombatantView;
            if (view == null || view.IsDead) return false;
            var wantsEnemy = targetKey == TargetKey.Monster || targetKey == TargetKey.MonsterAll;
            return wantsEnemy == view.IsEnemy;
        }

        public void Highlight(TargetKey targetKey, IDropTarget target, bool isActive)
        {
            var targetsAll = targetKey == TargetKey.CharacterAll || targetKey == TargetKey.MonsterAll;
            if (!targetsAll)
            {
                ((CombatantView)target).SetHighlight(isActive);
                return;
            }
            foreach (var view in targetKey == TargetKey.CharacterAll ? members : enemies)
                view.SetHighlight(isActive);
        }
    }
}
