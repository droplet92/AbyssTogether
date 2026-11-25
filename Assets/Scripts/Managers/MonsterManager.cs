using System.Collections.Generic;
using UnityEngine;

public class MonsterManager : MonoBehaviour
{
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private List<Monster> monsterSlots;
    
    public void Initialize()
    {
        var level = Progress.Instance.Level;
        var monsters = ContentService.Instance.FindLevel(level).monsters;

        for (int i = 0; i < monsterSlots.Count; i++)
        {
            if (i < monsters.Count)
            {
                monsterSlots[i].gameObject.SetActive(true);
                monsterSlots[i].Initialize(monsters[i]);
            }
            else
            {
                monsterSlots[i].gameObject.SetActive(false);
            }
        }
    }
}
