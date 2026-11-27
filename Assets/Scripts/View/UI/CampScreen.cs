using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public class CampScreen : MonoBehaviour
    {
        [SerializeField] private Button restButton;
        [SerializeField] private Button searchAreaButton;
        [SerializeField] private Button teamTalkButton;
        [SerializeField] private Image fadeOut;
        [SerializeField] private TMP_Text levelText;

        public event Action RestRequested;
        public event Action SearchRequested;
        public event Action TeamTalkRequested;

        public void Initialize(int level)
        {
            levelText.text = level.ToString();
            restButton.onClick.AddListener(() => RestRequested?.Invoke());
            searchAreaButton.onClick.AddListener(() => SearchRequested?.Invoke());
            teamTalkButton.onClick.AddListener(() => TeamTalkRequested?.Invoke());
        }

        public void FadeOut(Action onDone)
        {
            fadeOut.gameObject.SetActive(true);
            fadeOut.DOFade(1f, 1f)
                .OnComplete(() => onDone());
        }
    }
}
