using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultPanel : MonoBehaviour
{
    [SerializeField] private RewardPanel rewardPanel;
    [SerializeField] private TMP_Text labelWin;
    [SerializeField] private TMP_Text labelLose;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Button potionButton;
    [SerializeField] private Button itemButton;
    [SerializeField] private Button okButton;

    public event Action NextLevelChosen;
    public event Action DefeatConfirmed;

    public void Initialize()
    {
        potionButton.onClick.AddListener(ActivatePotionReward);
        itemButton.onClick.AddListener(ActivateItemReward);
        rewardPanel.AddConfirmListener(() => rewardPanel.gameObject.SetActive(false));
    }

    public void ShowWin()
    {
        int level = Progress.Instance.Level;

        ActivateItemButton(level);
        labelLose.gameObject.SetActive(false);
        okButton.onClick.AddListener(() => Win(level));
        canvasGroup.DOFade(1f, 0.5f);
    }

    public void ShowDefeat()
    {
        labelWin.gameObject.SetActive(false);
        potionButton.gameObject.SetActive(false);
        itemButton.gameObject.SetActive(false);
        okButton.onClick.AddListener(Defeat);
        canvasGroup.DOFade(1f, 0.5f);
    }

    private void ActivateItemButton(int level)
    {
        bool isBoss = level == 4 || level == 8 || level == 12;
        itemButton.gameObject.SetActive(isBoss);
    }
    private void Win(int level)
    {
        Progress.Instance.Level = level + 1;
        NextLevelChosen?.Invoke();
    }
    private void Defeat()
    {
        DefeatConfirmed?.Invoke();
    }
    private void ActivatePotionReward()
    {
        rewardPanel.gameObject.SetActive(true);
        rewardPanel.ShowPotion();
    }
    private void ActivateItemReward()
    {
        rewardPanel.gameObject.SetActive(true);
        rewardPanel.ShowItem();
    }
}
