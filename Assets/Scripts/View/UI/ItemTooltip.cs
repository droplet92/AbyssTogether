using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class ItemTooltip : MonoBehaviour
    {
        public static readonly Vector3 Offset = new Vector3(305f, -40f, 0);

        [SerializeField] private Image frameImage;
        [SerializeField] private TMP_Text itemName;
        [SerializeField] private TMP_Text itemDescription;

        private LocalizedString localizedName;
        private LocalizedString localizedDescription;

        void OnDestroy() => Unsubscribe();

        public void Show(LocalizedString name, LocalizedString description)
        {
            Unsubscribe();
            localizedName = name;
            localizedDescription = description;

            localizedName.StringChanged += OnNameChanged;
            localizedDescription.StringChanged += OnDescriptionChanged;

            localizedName.RefreshString();
            localizedDescription.RefreshString();
        }

        private void Unsubscribe()
        {
            if (localizedName != null)
                localizedName.StringChanged -= OnNameChanged;

            if (localizedDescription != null)
                localizedDescription.StringChanged -= OnDescriptionChanged;
        }
        private void OnNameChanged(string value) => itemName.text = value;
        private void OnDescriptionChanged(string value) => itemDescription.text = value;
    }
}
