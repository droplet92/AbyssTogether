using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CampSceneManager : MonoBehaviour
{
    [SerializeField] private RewardPanel rewardPanel;
    [SerializeField] private GameObject teamTalkPanel;
    [SerializeField] private Button restButton;
    [SerializeField] private Button searchAreaButton;
    [SerializeField] private Button teamTalkButton;
    [SerializeField] private Image fadeOut;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private StatusBar statusBar;
    [SerializeField] private SettingsPanel settingsPanel;
    [SerializeField] private DeckPanel deckPanel;

    private int level = 0;

    void Awake()
    {
        level = Progress.Instance.Level;
        levelText.text = level.ToString();

        restButton.onClick.AddListener(Rest);
        searchAreaButton.onClick.AddListener(OpenRewardPanel);
        teamTalkButton.onClick.AddListener(OpenTeamTalkPanel);

        restButton.onClick.AddListener(() => ExitCamp());
        rewardPanel.AddConfirmListener(() => ExitCamp());

        deckManager.Initialize();
        deckPanel.Initialize(deckManager);
        statusBar.Initialize(settingsPanel, deckPanel);
        rewardPanel.Initialize();
    }
    void Start()
    {
        statusBar.InitializeSlots(null);
    }

    public void ExitCamp()
    {
        Progress.Instance.Level = level + 1;

        fadeOut.gameObject.SetActive(true);
        fadeOut.DOFade(1f, 1f)
            .OnComplete(() => SceneManager.LoadScene(SceneName.Level.ToSceneString()));
    }

    private void Rest()
    {
        foreach (MemberKey member in Enum.GetValues(typeof(MemberKey)))
        {
            int hp = Party.Instance.GetHealth(member);
            if (hp <= 0) continue;

            Party.Instance.SetHealth(member, Mathf.Min(hp + 6, Party.Instance.MaxHealth(member)));
        }
    }
    private void OpenRewardPanel()
    {
        rewardPanel.gameObject.SetActive(true);
        rewardPanel.ShowItem();
    }
    private void OpenTeamTalkPanel()
    {
        teamTalkPanel.SetActive(true);
    }
}
