using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

public static class FontAtlasRebuilder
{
    [MenuItem("Tools/Rebuild Font Atlases")]
    public static void Rebuild()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var setup = EditorSceneManager.GetSceneManagerSetup();
        string characters;
        try
        {
            characters = TextCharacterCollector.Collect(includeScenes: true);
        }
        finally
        {
            if (setup.Length > 0) EditorSceneManager.RestoreSceneManagerSetup(setup);
        }

        foreach (var chain in FontFallbackChains.Load())
        {
            string remaining = characters;
            foreach (var font in chain)
                remaining = Rebuild(font, remaining);
            if (remaining.Length > 0)
                Debug.LogError($"No font in {chain[0].name} chain has: {remaining}");
        }
        AssetDatabase.SaveAssets();
    }

    // Keeps the asset's material object so texts that reference it stay connected.
    static string Rebuild(TMP_FontAsset asset, string characters)
    {
        var font = SourceFont(asset);
        int pointSize = (int)asset.faceInfo.pointSize;
        string lacking = new string(characters.Where(c => !HasGlyph(font, pointSize, c)).ToArray());
        string wanted = new string(characters.Except(lacking).ToArray());

        var generated = Generate(font, pointSize, asset.atlasPadding, asset.atlasRenderMode, wanted);
        var oldTexture = asset.atlasTexture;
        var texture = new Texture2D(generated.atlasWidth, generated.atlasHeight, TextureFormat.Alpha8, false)
        {
            name = oldTexture.name,
            filterMode = oldTexture.filterMode,
        };
        texture.LoadRawTextureData(generated.atlasTexture.GetRawTextureData());
        texture.Apply(false, false);
        AssetDatabase.AddObjectToAsset(texture, asset);

        var target = new SerializedObject(asset);
        var source = new SerializedObject(generated);
        foreach (var name in new[] { "m_GlyphTable", "m_CharacterTable", "m_UsedGlyphRects", "m_FreeGlyphRects", "m_AtlasWidth", "m_AtlasHeight" })
            target.CopyFromSerializedProperty(source.FindProperty(name));
        target.ApplyModifiedPropertiesWithoutUndo();

        asset.atlasTextures = new[] { texture };
        asset.material.SetTexture(ShaderUtilities.ID_MainTex, texture);
        asset.material.SetFloat(ShaderUtilities.ID_TextureWidth, texture.width);
        asset.material.SetFloat(ShaderUtilities.ID_TextureHeight, texture.height);
        Object.DestroyImmediate(oldTexture, true);
        asset.ReadFontAssetDefinition();
        EditorUtility.SetDirty(asset);

        Debug.Log($"{asset.name}: {asset.characterTable.Count} glyphs, atlas {texture.width}x{texture.height}");
        return lacking;
    }

    static Font SourceFont(TMP_FontAsset asset)
    {
        var guid = new SerializedObject(asset).FindProperty("m_SourceFontFileGUID").stringValue;
        return AssetDatabase.LoadAssetAtPath<Font>(AssetDatabase.GUIDToAssetPath(guid));
    }

    static TMP_FontAsset Generate(Font font, int pointSize, int padding, GlyphRenderMode mode, string characters)
    {
        foreach (var size in new[] { 256, 512, 1024, 2048, 4096 })
        {
            var generated = TMP_FontAsset.CreateFontAsset(font, pointSize, padding, mode, size, size, AtlasPopulationMode.Dynamic, false);
            if (generated.TryAddCharacters(characters, out var missing) || string.IsNullOrEmpty(missing))
                return generated;
        }
        throw new System.InvalidOperationException($"{font.name}: characters do not fit in a 4096 atlas");
    }

    static bool HasGlyph(Font font, int pointSize, char c)
    {
        FontEngine.LoadFontFace(font, pointSize);
        return FontEngine.TryGetGlyphIndex(c, out var index) && index != 0;
    }
}
