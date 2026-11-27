using System;
using TMPro;
using UnityEngine;

namespace AbyssTogether.View
{
    public class LevelScreen : MonoBehaviour
    {
        [SerializeField] private TMP_Text levelText;
        [SerializeField] private LevelView levelView;

        public event Action NodeHovered;
        public event Action NodeClicked;

        public void Show(int level)
        {
            levelText.text = level.ToString();
            levelView.Show(level);
            levelView.NodeHovered += () => NodeHovered?.Invoke();
            levelView.NodeClicked += () => NodeClicked?.Invoke();
        }
    }
}
