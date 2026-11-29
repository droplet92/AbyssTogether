using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.Localization.Tables;

namespace AbyssTogether.Editor
{
    public static class TextCharacterCollector
    {
        public static string Collect()
        {
            var candidates = FindAll<TextCharacterSettings>();
            if (candidates.Count != 1)
                throw new System.InvalidOperationException($"The project needs exactly one {nameof(TextCharacterSettings)} asset, but has {candidates.Count}.");

            var settings = candidates[0];
            var texts = CollectStringTableTexts()
                .Concat(CollectDataTexts(settings.DataFolders))
                .Concat(CollectPrefabTexts(settings.PrefabFolders));

            return GetDistinctCharacters(texts);
        }

        private static List<T> FindAll<T>() where T : Object
            => LoadAll<T>(AssetDatabase.FindAssets($"t:{typeof(T).Name}"));

        private static List<T> FindAllIn<T>(IReadOnlyList<string> folders) where T : Object
            => LoadAll<T>(AssetDatabase.FindAssets($"t:{typeof(T).Name}", folders.ToArray()));

        private static List<T> LoadAll<T>(IEnumerable<string> guids) where T : Object
            => guids
                .Select(guid => AssetDatabase.LoadAssetAtPath<T>(AssetDatabase.GUIDToAssetPath(guid)))
                .ToList();

        private static List<string> CollectStringTableTexts()
            => FindAll<StringTable>()
                .SelectMany(table => table.Values)
                .Select(entry => entry.Value)
                .Where(value => value != null)
                .ToList();

        private static List<string> CollectDataTexts(IReadOnlyList<string> folders)
            => FindAllIn<ScriptableObject>(folders)
                .SelectMany(ReadSerializedStrings)
                .ToList();

        private static List<string> ReadSerializedStrings(Object asset)
        {
            var strings = new List<string>();
            var property = new SerializedObject(asset).GetIterator();

            while (property.Next(true))
            {
                if (property.propertyType == SerializedPropertyType.String)
                    strings.Add(property.stringValue);
            }

            return strings;
        }

        // TODO: Move the language names in SettingsPanel.prefab to a table, then stop reading prefabs; the rest of their text is layout placeholders.
        private static List<string> CollectPrefabTexts(IReadOnlyList<string> folders)
            => FindAllIn<GameObject>(folders)
                .SelectMany(prefab => prefab.GetComponentsInChildren<MonoBehaviour>(true))
                .Where(component => component != null)
                .SelectMany(ReadSerializedStrings)
                .ToList();

        private static string GetDistinctCharacters(IEnumerable<string> texts)
        {
            const string richTextTag = "<[^>]*>";
            var characters = new SortedSet<char>(GetPrintableAscii());

            foreach (var text in texts)
            {
                var visibleCharacters = Regex.Replace(text, richTextTag, "").Where(character => !char.IsControl(character));
                characters.UnionWith(visibleCharacters);
            }

            return new string(characters.ToArray());
        }

        private static IEnumerable<char> GetPrintableAscii() => Enumerable.Range(' ', '~' - ' ' + 1).Select(code => (char)code);
    }
}
