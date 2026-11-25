using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TurnManager : MonoBehaviour
{
    [SerializeField] private CanvasGroup nextTurn;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private ResultPanelView resultPanel;
    [SerializeField] private HandView handUI;
    [SerializeField] private Button endTurnButton;
    [SerializeField] private List<Character> characterList;
    [SerializeField] private List<Monster> monsterList;

    public event Action FinalLevelCleared;

    private int nDraws = 4;
    private int playerCharacter;

    public void Initialize()
    {
        playerCharacter = Party.Instance.PlayerCharacter - 1;

        int level = Progress.Instance.Level;
        levelText.text = level.ToString();

        endTurnButton.onClick.AddListener(EndTurn);
        endTurnButton.gameObject.SetActive(false);

        StartCoroutine(StartTurn());
    }
    void Update()
    {
        if (monsterList.All((Monster monster) => monster.IsDead()))
        {
            foreach (var character in characterList)
                Party.Instance.SetHealth(character.Member, character.CurrentHealth);

            if (Progress.Instance.Level == ContentService.Instance.LastLevel)
            {
                gameObject.SetActive(false);
                FinalLevelCleared?.Invoke();
            }
            else
            {
                resultPanel.gameObject.SetActive(true);
                resultPanel.ShowWin(Progress.Instance.Level);
                gameObject.SetActive(false);
            }
        }
        else if (characterList[playerCharacter].IsDead())
        {
            resultPanel.gameObject.SetActive(true);
            resultPanel.ShowDefeat();
            gameObject.SetActive(false);
        }
    }

    public void ReduceDraw(int n)
    {
        nDraws -= n;
    }
    
    private void EndTurn()
    {
        endTurnButton.gameObject.SetActive(false);
        StartCoroutine(EndTurnRoutine());
    }
    private IEnumerator StartTurn()
    {
        nextTurn.gameObject.SetActive(true);
        nextTurn.DOFade(1f, 0.2f);
        yield return new WaitForSeconds(1.5f);

        nextTurn.DOFade(0f, 0.2f)
            .OnComplete(() => nextTurn.gameObject.SetActive(false));

        foreach (var character in characterList)
            character.UpdateDefense(-character.Defense);

        for (int i = 0; i < nDraws; i++)
        {
            handUI.DrawCard();
            yield return new WaitForSeconds(0.5f);
        }
        nDraws = 4;
        handUI.SetFreeze(0);
        endTurnButton.gameObject.SetActive(true);
    }
    private IEnumerator EndTurnRoutine()
    {
        yield return StartCoroutine(handUI.DiscardAll());
        
        foreach (var monster in monsterList)
        {
            monster.UpdateDefense(-monster.Defense);
            yield return StartCoroutine(monster.DoAction());
        }
        yield return StartCoroutine(StartTurn());
    }
}
