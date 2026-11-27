using AbyssTogether.Keys;
using AbyssTogether.Progress;
using AbyssTogether.View;
using UnityEngine;

namespace AbyssTogether.Scenes
{
    public class LevelScene : MonoBehaviour
    {
        [SerializeField] private LevelScreen levelScreen;
        [SerializeField] private StatusBarView statusBar;
        [SerializeField] private SettingsScreen settingsPanel;
        [SerializeField] private DeckPanelView deckPanel;

        void Awake() => ShowLevelMap();
        void Start() => ScreenLinks.ShowStatusBar(statusBar, null);

        private void ShowLevelMap()
        {
            levelScreen.Show(RunProgress.Instance.Level);
            levelScreen.NodeHovered += PlayFocusSound;
            levelScreen.NodeClicked += EnterCurrentLevel;
            ConnectPanels();
        }

        private void ConnectPanels()
        {
            deckPanel.Initialize(Party.Instance.LoadDeckCards());
            ScreenLinks.ConnectSettings(settingsPanel);
            ScreenLinks.ConnectStatusBar(statusBar, settingsPanel, deckPanel);
        }

        private static void PlayFocusSound() => AudioService.Instance.Play(SoundKey.Focus);

        private void EnterCurrentLevel()
        {
            AudioService.Instance.Play(SoundKey.Click);

            if (ContentService.Instance.FindLevel(RunProgress.Instance.Level).IsCamp)
                SceneService.Instance.Load(SceneKey.Camp);
            else if (SceneService.Instance.TryLoadAfter(SceneKey.Battle, AudioService.FadeSeconds))
                AudioService.Instance.CrossFade(MusicKey.NonBattle, MusicKey.Battle);
        }
    }
}
