using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class StatusBarView : MonoBehaviour
    {
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button deckButton;
        [SerializeField] private List<ItemSlotWidget> items;
        [SerializeField] private List<PotionSlotWidget> potions;

        void Update() => RequestBackOnEscape();

        public IReadOnlyList<ItemSlotWidget> Items => items;
        public IReadOnlyList<PotionSlotWidget> Potions => potions;

        public event Action SettingsRequested;
        public event Action DeckRequested;
        public event Action BackRequested;

        public void Initialize()
        {
            settingsButton.onClick.AddListener(() => SettingsRequested?.Invoke());
            deckButton.onClick.AddListener(() => DeckRequested?.Invoke());
        }

        private void RequestBackOnEscape()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                BackRequested?.Invoke();
        }
    }
}
