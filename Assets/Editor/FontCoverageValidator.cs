using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

namespace AbyssTogether.Editor
{
    public class FontCoverageValidator : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report) => Validate();

        private static void Validate()
        {
            var characters = TextCharacterCollector.Collect();
            var missing = FindMissing(characters);
            if (missing.Any()) throw new BuildFailedException(Describe(missing));
        }

        private static IReadOnlyList<(TMP_FontAsset fontAsset, List<char> missingCharacters)> FindMissing(IEnumerable<char> characters)
        {
            var missing = new List<(TMP_FontAsset fontAsset, List<char> missingCharacters)>();
            foreach (var fontAsset in TextFontAssetFinder.FindAllInBuildScenes())
            {
                var missingCharacters = characters.Where(c => !fontAsset.HasCharacter(c, searchFallbacks: true)).ToList();
                if (missingCharacters.Any())
                    missing.Add((fontAsset, missingCharacters));
            }
            return missing;
        }

        private static string Describe(IEnumerable<(TMP_FontAsset fontAsset, List<char> missingCharacters)> missing)
        {
            const string header = "Characters missing from font assets. Run Tools/Rebuild Font Atlases.";
            return header + "\n" + string.Join("\n", missing.Select(m => $"{m.fontAsset.name}: {string.Concat(m.missingCharacters)}"));
        }
    }
}
