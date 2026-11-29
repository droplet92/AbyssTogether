using TMPro;
using UnityEditor;
using UnityEngine;

namespace AbyssTogether.Editor
{
    public static class FontAtlasRedrawer
    {
        public static void Redraw(TMP_FontAsset fontAsset, Font sourceFont, string characters)
        {
            // A font asset cannot redraw its own atlas, so a new font asset draws it and the result is copied.
            // The original font asset is kept because texts and materials refer to it.
            var newFontAsset = CreateFontAsset(fontAsset, sourceFont, characters);
            CopyAtlas(from: newFontAsset, to: fontAsset);
            DestroyTemporary(newFontAsset);
        }

        private static TMP_FontAsset CreateFontAsset(TMP_FontAsset template, Font sourceFont, string characters)
        {
            foreach (var size in new[] { 256, 512, 1024, 2048, 4096 })
            {
                var fontAsset = TMP_FontAsset.CreateFontAsset(sourceFont, template.faceInfo.pointSize, template.atlasPadding, template.atlasRenderMode, size, size, AtlasPopulationMode.Dynamic, false);
                if (fontAsset.TryAddCharacters(characters, out var missing) || string.IsNullOrEmpty(missing))
                    return fontAsset;

                DestroyTemporary(fontAsset);
            }

            throw new System.InvalidOperationException($"{sourceFont.name}: characters do not fit in a 4096 atlas");
        }

        private static void DestroyTemporary(TMP_FontAsset fontAsset)
        {
            // A font asset made in memory owns its atlas texture and material, which must go with it.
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
