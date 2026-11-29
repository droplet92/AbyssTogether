using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

namespace AbyssTogether.Editor
{
    public static class FontAtlasRebuilder
    {
        [MenuItem("Tools/Rebuild Font Atlases")]
        private static void RebuildFontAtlases()
        {
            try
            {
                var characters = TextCharacterCollector.Collect();
                var undrawable = new SortedSet<char>();

                foreach (var primaryFontAsset in TextFontAssetFinder.FindPrimaryInBuildScenes())
                {
                    var fallbackFontAsset = primaryFontAsset.fallbackFontAssetTable.Single();
                    var (primaryCharacters, leftover) = SplitByGlyph(primaryFontAsset, characters);
                    var (fallbackCharacters, unsupported) = SplitByGlyph(fallbackFontAsset, leftover);

                    RebuildFontAtlas(primaryFontAsset, primaryCharacters);
                    RebuildFontAtlas(fallbackFontAsset, fallbackCharacters);
                    undrawable.UnionWith(unsupported);
                }

                if (undrawable.Any())
                    throw new System.InvalidOperationException($"No font has a glyph for: {string.Concat(undrawable)}");
            }
            catch (System.Exception exception)
            {
                Debug.LogException(exception);
                EditorUtility.DisplayDialog("Rebuild Font Atlases", exception.Message, "OK");
            }
        }

        private static (string drawable, string undrawable) SplitByGlyph(TMP_FontAsset fontAsset, string characters)
        {
            var sourceFont = LoadSourceFont(fontAsset);
            var byGlyph = characters.ToLookup(character => HasGlyph(sourceFont, character));
            return (string.Concat(byGlyph[true]), string.Concat(byGlyph[false]));
        }

        private static Font LoadSourceFont(TMP_FontAsset fontAsset)
        {
            var path = AssetDatabase.GUIDToAssetPath(fontAsset.creationSettings.sourceFontFileGUID);
            var sourceFont = AssetDatabase.LoadAssetAtPath<Font>(path);
            if (sourceFont == null)
                throw new System.InvalidOperationException($"{fontAsset.name} has no source font file in its creation settings.");

            return sourceFont;
        }

        private static bool HasGlyph(Font sourceFont, char character)
        {
            FontEngine.LoadFontFace(sourceFont);
            return FontEngine.TryGetGlyphIndex(character, out var index) && index != 0;
        }

        private static void RebuildFontAtlas(TMP_FontAsset fontAsset, string characters)
        {
            FontAtlasRedrawer.Redraw(fontAsset, LoadSourceFont(fontAsset), characters);
            EditorUtility.SetDirty(fontAsset);
            AssetDatabase.SaveAssetIfDirty(fontAsset);
        }
    }
}
