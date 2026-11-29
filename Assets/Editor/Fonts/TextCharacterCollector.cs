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
        private static readonly Regex RichTextTag = new Regex("<[^>]*>", RegexOptions.Compiled);

        public static string Collect() => GetDistinctCharacters(CollectStringTableTexts().Concat(CollectGameDatabaseTexts()).Concat(CollectPrefabTexts()));

        private static IEnumerable<string> CollectStringTableTexts()
            => AssetRepository.FindAll<StringTable>()
                .SelectMany(t => t.Values)
                .Select(e => e.Value);

        private static IEnumerable<string> CollectGameDatabaseTexts()
            => AssetRepository.FindAll<ScriptableObject>("Assets/GameDatabase")
                .SelectMany(ReadSerializedStrings);

        // TODO: Move the language names in SettingsPanel.prefab to a table, then stop reading prefabs; the rest of their text is layout placeholders.
        private static IEnumerable<string> CollectPrefabTexts()
            => AssetRepository.FindAll<GameObject>("Assets")
                .SelectMany(p => p.GetComponentsInChildren<MonoBehaviour>(true))
                .Where(c => c != null)
                .SelectMany(ReadSerializedStrings);

        private static IEnumerable<string> ReadSerializedStrings(Object asset)
        {
            var property = new SerializedObject(asset).GetIterator();
            while (property.Next(true))
                if (property.propertyType == SerializedPropertyType.String)
                    yield return property.stringValue;
        }

        private static string GetDistinctCharacters(IEnumerable<string> texts)
        {
            var characters = new HashSet<char>(GetPrintableAscii());
            foreach (var text in texts.Where(t => t != null))
                characters.UnionWith(RichTextTag.Replace(text, "").Where(c => !char.IsControl(c)));
            return new string(characters.OrderBy(c => c).ToArray());
        }

        private static IEnumerable<char> GetPrintableAscii() => Enumerable.Range(' ', '~' - ' ' + 1).Select(i => (char)i);
    }
}
