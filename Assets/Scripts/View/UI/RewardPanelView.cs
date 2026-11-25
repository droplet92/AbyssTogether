using System;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

public class RewardPanelView : MonoBehaviour
{
    [SerializeField] private Image image;
    [SerializeField] private TMP_Text description;
    [SerializeField] private TMP_Text notice;
    [SerializeField] private LocalizedString potionDiscardedNotice;
    [SerializeField] private LocalizedString itemOwnedNotice;
    [SerializeField, Optional] private Button potionButton;
    [SerializeField, Optional] private Button itemButton;
    [SerializeField] private Button okButton;

    private LocalizedString localizedDescription;
    private LocalizedString localizedNotice;

    void OnDestroy()
    {
        if (localizedDescription != null)
            localizedDescription.StringChanged -= OnStringChanged;

        HideNotice();
    }

    public void AddConfirmListener(Action action)
    {
        okButton.onClick.AddListener(() => action());
    }
    public void ShowPotion(PotionData potion, bool discarded)
    {
        potionButton.gameObject.SetActive(false);

        image.sprite = potion.potionImage;

        localizedDescription = potion.description;
        localizedDescription.StringChanged += OnStringChanged;
        localizedDescription.RefreshString();

        HideNotice();
        if (discarded)
            ShowNotice(potionDiscardedNotice);
    }
    public void ShowItem(EquipmentData item, bool alreadyOwned)
    {
        itemButton?.gameObject.SetActive(false);

        image.sprite = item.equipmentImage;

        localizedDescription = item.description;
        localizedDescription.StringChanged += OnStringChanged;
        localizedDescription.RefreshString();

        HideNotice();
        if (alreadyOwned)
            ShowNotice(itemOwnedNotice);
    }

    private void OnStringChanged(string value)
    {
        description.text = value;
    }

    private void ShowNotice(LocalizedString text)
    {
        localizedNotice = text;
        localizedNotice.StringChanged += OnNoticeChanged;
        localizedNotice.RefreshString();
        notice.gameObject.SetActive(true);
    }
    private void HideNotice()
    {
        if (localizedNotice != null)
            localizedNotice.StringChanged -= OnNoticeChanged;

        localizedNotice = null;
        notice.gameObject.SetActive(false);
    }
    private void OnNoticeChanged(string value)
    {
        notice.text = value;
    }
}
