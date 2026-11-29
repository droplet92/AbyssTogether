using System;
using AbyssTogether.Definitions;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace AbyssTogether.View
{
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

        void OnDestroy() => Unsubscribe();

        public void AddConfirmListener(Action action) => okButton.onClick.AddListener(() => action());

        public void ShowPotion(PotionData potion, bool discarded)
        {
            if (potionButton != null)
                potionButton.gameObject.SetActive(false);

            image.sprite = potion.potionImage;
            ShowDescription(potion.description);

            HideNotice();
            if (discarded)
                ShowNotice(potionDiscardedNotice);
        }

        public void ShowItem(EquipmentData item, bool alreadyOwned)
        {
            if (itemButton != null)
                itemButton.gameObject.SetActive(false);

            image.sprite = item.equipmentImage;
            ShowDescription(item.description);

            HideNotice();
            if (alreadyOwned)
                ShowNotice(itemOwnedNotice);
        }

        private LocalizedString localizedDescription;
        private LocalizedString localizedNotice;

        private void Unsubscribe()
        {
            if (localizedDescription != null)
                localizedDescription.StringChanged -= OnDescriptionChanged;

            HideNotice();
        }

        private void ShowDescription(LocalizedString text)
        {
            if (localizedDescription != null)
                localizedDescription.StringChanged -= OnDescriptionChanged;

            localizedDescription = text;
            localizedDescription.StringChanged += OnDescriptionChanged;
            localizedDescription.RefreshString();
        }

        private void OnDescriptionChanged(string value) => description.text = value;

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

        private void OnNoticeChanged(string value) => notice.text = value;
    }
}
