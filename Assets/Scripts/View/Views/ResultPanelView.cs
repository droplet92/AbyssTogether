using System;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class ResultPanelView : MonoBehaviour
    {
        [SerializeField] private TMP_Text labelWin;
        [SerializeField] private TMP_Text labelLose;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Button potionButton;
        [SerializeField] private Button itemButton;
        [SerializeField] private Button okButton;

        public event Action<int> NextLevelChosen;
        public event Action DefeatConfirmed;
        public event Action PotionRewardChosen;
        public event Action ItemRewardChosen;

        public void Initialize()
        {
            potionButton.onClick.AddListener(ChoosePotionReward);
            itemButton.onClick.AddListener(ChooseItemReward);
        }

        public void ShowWin(int level)
        {
            itemButton.gameObject.SetActive(IsBossLevel(level));
            labelLose.gameObject.SetActive(false);
            okButton.onClick.AddListener(() => ChooseNextLevel(level));
            canvasGroup.DOFade(1f, 0.5f);
        }

        public void ShowDefeat()
        {
            labelWin.gameObject.SetActive(false);
            potionButton.gameObject.SetActive(false);
            itemButton.gameObject.SetActive(false);
            okButton.onClick.AddListener(ConfirmDefeat);
            canvasGroup.DOFade(1f, 0.5f);
        }

        private static readonly int[] BossLevels = { 4, 8, 12 };

        private static bool IsBossLevel(int level) => BossLevels.Contains(level);
        private void ChooseNextLevel(int level) => NextLevelChosen?.Invoke(level);
        private void ConfirmDefeat() => DefeatConfirmed?.Invoke();
        private void ChoosePotionReward() => PotionRewardChosen?.Invoke();
        private void ChooseItemReward() => ItemRewardChosen?.Invoke();
    }
}
