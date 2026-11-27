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
            var characters = TextCharacterCollector.Collect();
            foreach (var fontAsset in TextFontAssetFinder.FindAllInBuildScenes())
                RebuildFontAsset(fontAsset, characters);
        }

        private static void RebuildFontAsset(TMP_FontAsset fontAsset, IEnumerable<char> characters)
        {
            var drawables = characters.Where(c => HasGlyph(fontAsset, c)).ToList();
            var undrawables = characters.Except(drawables).ToList();

            RebuildAtlas(fontAsset, drawables);
            AssetRepository.Save(fontAsset);

            if (!undrawables.Any()) return;

            var fallback = fontAsset.fallbackFontAssetTable.FirstOrDefault();
            if (fallback == null)
            {
                EditorUtility.DisplayDialog("Rebuild Font Atlases", $"No font has a glyph for: {string.Concat(undrawables)}", "OK");
                return;
            }

            RebuildFontAsset(fallback, undrawables);
        }

        private static bool HasGlyph(TMP_FontAsset fontAsset, char c)
        {
            FontEngine.LoadFontFace(SourceFont(fontAsset));
            return FontEngine.TryGetGlyphIndex(c, out var index) && index != 0;
        }

        private static Font SourceFont(TMP_FontAsset fontAsset)
        {
            var sourceFont = AssetRepository.LoadByGuid<Font>(fontAsset.creationSettings.sourceFontFileGUID);
            if (sourceFont == null) throw new System.InvalidOperationException($"{fontAsset.name} has no source font file in its creation settings.");
            return sourceFont;
        }

        // A font asset cannot redraw its own atlas, so a new font asset draws it and the result is copied.
        // The original font asset is kept because texts and materials refer to it.
        private static void RebuildAtlas(TMP_FontAsset fontAsset, IEnumerable<char> characters)
        {
            var newFontAsset = CreateFontAsset(fontAsset, characters);
            CopyAtlas(from: newFontAsset, to: fontAsset);
            DestroyTemporary(newFontAsset);
        }

        private static TMP_FontAsset CreateFontAsset(TMP_FontAsset template, IEnumerable<char> characters)
        {
            var sourceFont = SourceFont(template);
            var text = string.Concat(characters);
            foreach (var size in new[] { 256, 512, 1024, 2048, 4096 })
            {
                var fontAsset = TMP_FontAsset.CreateFontAsset(sourceFont, template.faceInfo.pointSize, template.atlasPadding, template.atlasRenderMode, size, size, AtlasPopulationMode.Dynamic, false);
                if (fontAsset.TryAddCharacters(text, out var missing) || string.IsNullOrEmpty(missing))
                    return fontAsset;

                DestroyTemporary(fontAsset);
            }
            throw new System.InvalidOperationException($"{sourceFont.name}: characters do not fit in a 4096 atlas");
        }

        // A font asset made in memory owns its atlas texture and material, which must go with it.
        private static void DestroyTemporary(TMP_FontAsset fontAsset)
        {
            Object.DestroyImmediate(fontAsset.material);
            Object.DestroyImmediate(fontAsset.atlasTexture);
            Object.DestroyImmediate(fontAsset);
        }

        private static void CopyAtlas(TMP_FontAsset from, TMP_FontAsset to)
        {
            CopyTexture(from.atlasTexture, to.atlasTexture);
            CopyGlyphTables(from, to);
            UpdateMaterial(to);
        }

        private static void CopyTexture(Texture2D from, Texture2D to)
        {
            to.Reinitialize(from.width, from.height);
            to.LoadRawTextureData(from.GetRawTextureData());
            to.Apply(false, false);
        }

        private static void CopyGlyphTables(TMP_FontAsset from, TMP_FontAsset to)
        {
            var serializedFrom = new SerializedObject(from);
            var serializedTo = new SerializedObject(to);
            foreach (var name in new[] { "m_GlyphTable", "m_CharacterTable", "m_UsedGlyphRects", "m_FreeGlyphRects", "m_AtlasWidth", "m_AtlasHeight" })
                serializedTo.CopyFromSerializedProperty(serializedFrom.FindProperty(name));
            serializedTo.ApplyModifiedPropertiesWithoutUndo();  // Skips Ctrl+Z history: menu tool changes need no undo.
            to.ReadFontAssetDefinition();                       // Rebuilds TMP's lookup cache from the copied tables.
        }

        private static void UpdateMaterial(TMP_FontAsset fontAsset)
        {
            fontAsset.material.SetFloat(ShaderUtilities.ID_TextureWidth, fontAsset.atlasTexture.width);
            fontAsset.material.SetFloat(ShaderUtilities.ID_TextureHeight, fontAsset.atlasTexture.height);
        }
    }
}
