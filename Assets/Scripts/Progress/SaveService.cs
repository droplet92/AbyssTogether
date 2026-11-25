using UnityEngine;

public class SaveService
{
    public static SaveService Instance { get; private set; }

    public static void Open()
    {
        if (Instance != null) throw new System.InvalidOperationException("SaveService is already open.");
        Instance = new SaveService();
    }

    public int GetInt(string key, int defaultValue = 0) => PlayerPrefs.GetInt(key, defaultValue);
    public void SetInt(string key, int value) => PlayerPrefs.SetInt(key, value);
    public string GetString(string key) => PlayerPrefs.GetString(key);
    public void SetString(string key, string value) => PlayerPrefs.SetString(key, value);
}
