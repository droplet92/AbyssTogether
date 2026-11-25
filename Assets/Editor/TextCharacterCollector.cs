using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Localization.Tables;

public static class TextCharacterCollector
{
    public static string Collect(bool includeScenes)
    {
        var set = new HashSet<char>();
        void Add(string s)
        {
            if (s == null) return;
            foreach (var c in Regex.Replace(s, "<[^>]*>", ""))
                if (!char.IsControl(c)) set.Add(c);
        }
        void AddSerializedStrings(Object o)
        {
            var it = new SerializedObject(o).GetIterator();
            while (it.Next(true))
                if (it.propertyType == SerializedPropertyType.String) Add(it.stringValue);
        }

        for (char c = ' '; c <= '~'; c++) set.Add(c);

        foreach (var guid in AssetDatabase.FindAssets("t:StringTable"))
            foreach (var entry in AssetDatabase.LoadAssetAtPath<StringTable>(AssetDatabase.GUIDToAssetPath(guid)).Values)
                Add(entry.Value);

        foreach (var guid in AssetDatabase.FindAssets("t:ScriptableObject", new[] { "Assets/GameDatabase" }))
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(AssetDatabase.GUIDToAssetPath(guid)))
                if (o is ScriptableObject) AddSerializedStrings(o);

        if (includeScenes)
        {
            foreach (var scene in EditorBuildSettings.scenes.Where(s => s.enabled))
                foreach (var root in EditorSceneManager.OpenScene(scene.path, OpenSceneMode.Single).GetRootGameObjects())
                    foreach (var component in root.GetComponentsInChildren<MonoBehaviour>(true))
                        if (component != null) AddSerializedStrings(component);

            foreach (var guid in AssetDatabase.FindAssets("t:Prefab", new[] { "Assets" }))
                foreach (var component in AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid)).GetComponentsInChildren<MonoBehaviour>(true))
                    if (component != null) AddSerializedStrings(component);
        }
        return new string(set.OrderBy(c => c).ToArray());
    }
}
