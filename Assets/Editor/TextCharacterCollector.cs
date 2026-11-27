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

        public static string Collect() => CharactersOf(StringTableTexts().Concat(GameDatabaseTexts()).Concat(PrefabTexts()));

        private static IEnumerable<string> StringTableTexts()
        {
            return AssetRepository.FindAll<StringTable>()
                .SelectMany(table => table.Values)
                .Select(entry => entry.Value);
        }

        private static IEnumerable<string> GameDatabaseTexts()
        {
            return AssetRepository.FindAll<ScriptableObject>("Assets/GameDatabase")
                .SelectMany(SerializedStrings);
        }

        // TODO: Move the language names in SettingsPanel.prefab to a table, then stop reading prefabs; the rest of their text is layout placeholders.
        private static IEnumerable<string> PrefabTexts()
        {
            return AssetRepository.FindAll<GameObject>("Assets")
                .SelectMany(prefab => prefab.GetComponentsInChildren<MonoBehaviour>(true))
                .Where(component => component != null)
                .SelectMany(SerializedStrings);
        }

        private static IEnumerable<string> SerializedStrings(Object asset)
        {
            var property = new SerializedObject(asset).GetIterator();
            while (property.Next(true))
                if (property.propertyType == SerializedPropertyType.String)
                    yield return property.stringValue;
        }

        private static string CharactersOf(IEnumerable<string> texts)
        {
            var characters = new HashSet<char>(PrintableAscii());
            foreach (var text in texts.Where(text => text != null))
                characters.UnionWith(RichTextTag.Replace(text, "").Where(c => !char.IsControl(c)));
            return new string(characters.OrderBy(c => c).ToArray());
        }

        private static IEnumerable<char> PrintableAscii() => Enumerable.Range(' ', '~' - ' ' + 1).Select(i => (char)i);
    }
}
