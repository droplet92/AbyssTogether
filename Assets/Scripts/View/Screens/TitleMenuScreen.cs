using System;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class TitleMenuScreen : MonoBehaviour
    {
        [SerializeField] private Button startButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button exitButton;

        void Update() => RequestBackOnEscape();

        public event Action StartRequested;
        public event Action SettingsRequested;
        public event Action QuitRequested;
        public event Action BackRequested;

        public void Initialize()
        {
            startButton.onClick.AddListener(() => StartRequested?.Invoke());
            settingsButton.onClick.AddListener(() => SettingsRequested?.Invoke());
            exitButton.onClick.AddListener(() => QuitRequested?.Invoke());
        }

        private void RequestBackOnEscape()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
                BackRequested?.Invoke();
        }
    }
}
