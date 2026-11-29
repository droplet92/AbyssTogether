using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;

namespace AbyssTogether.Editor
{
    public static class TextFontAssetFinder
    {
        public static IReadOnlyList<TMP_FontAsset> FindPrimaryInBuildScenes()
        {
            var all = FindAllInBuildScenes();
            var fallbacks = all.SelectMany(fontAsset => fontAsset.fallbackFontAssetTable);
            return all.Except(fallbacks).ToList();
        }

        private static List<TMP_FontAsset> FindAllInBuildScenes()
        {
            var scenes = EditorBuildSettings.scenes
                .Where(scene => scene.enabled)
                .Select(scene => scene.path)
                .ToArray();

            return AssetDatabase.GetDependencies(scenes, true)
                .Select(AssetDatabase.LoadAssetAtPath<TMP_FontAsset>)
                .Where(fontAsset => fontAsset != null)
                .ToList();
        }
    }
}
