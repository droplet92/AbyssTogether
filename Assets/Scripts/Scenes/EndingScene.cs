using System;
using System.Collections.Generic;
using AbyssTogether.Keys;
using AbyssTogether.Progress;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.Scenes
{
    public class EndingScene : MonoBehaviour
    {
        [SerializeField] private Image background;
        [SerializeField] private TMP_Text escapeTime;
        [SerializeField] private List<Sprite> backgroundList;
        [SerializeField] private Button openingButton;

        void Awake() => ShowEnding();

        private void ShowEnding()
        {
            ShowEscapeTime();
            ShowPlayerBackground();
            openingButton.onClick.AddListener(ReturnToOpening);
        }

        private void ShowEscapeTime()
        {
            var startTime = new DateTime(long.Parse(RunProgress.Instance.StartTime), DateTimeKind.Utc);
            var elapsed = DateTime.UtcNow - startTime;
            escapeTime.text = $"{(int)elapsed.TotalMinutes}:{elapsed.Seconds:D2}";
        }

        private void ShowPlayerBackground() => background.sprite = backgroundList[Party.Instance.PlayerCharacter - 1];

        private void ReturnToOpening()
        {
            AudioService.Instance.StopAll();
            SceneService.Instance.Load(SceneKey.Opening);
        }
    }
}
