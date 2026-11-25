using System.Collections;
using UnityEngine;

public class DataManager : MonoBehaviour
{
    public static DataManager Instance { get; private set; }

    public void Register()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SaveService.Open();
            Party.Open(SaveService.Instance, ContentService.Instance);
            Progress.Open(SaveService.Instance);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public IEnumerator Initialize()
    {
        InitializeNewGame();
        yield break;
    }

    public void InitializeNewGame()
    {
        Progress.Instance.StartNew();
        Party.Instance.StartNew();
    }
}
