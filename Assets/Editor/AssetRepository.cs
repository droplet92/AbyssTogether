using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AbyssTogether.Editor
{
    public static class AssetRepository
    {
        public static IEnumerable<T> FindAll<T>(string folder = null) where T : Object
        {
            var filter = $"t:{typeof(T).Name}";
            var guids = folder == null
                ? AssetDatabase.FindAssets(filter)
                : AssetDatabase.FindAssets(filter, new[] { folder });
            return guids.Select(LoadByGuid<T>);
        }

        public static IEnumerable<T> FindAllInBuildScenes<T>() where T : Object
        {
            var scenes = EditorBuildSettings.scenes
                .Where(s => s.enabled)
                .Select(s => s.path)
                .ToArray();

            return AssetDatabase.GetDependencies(scenes, true)
                .Select(Load<T>)
                .Where(a => a != null);
        }

        public static T Load<T>(string path) where T : Object => AssetDatabase.LoadAssetAtPath<T>(path);

        public static T LoadByGuid<T>(string guid) where T : Object => Load<T>(AssetDatabase.GUIDToAssetPath(guid));

        public static bool IsOfType<T>(string path) => AssetDatabase.GetMainAssetTypeAtPath(path) == typeof(T);

        public static void Save(Object asset)
        {
            EditorUtility.SetDirty(asset);
            AssetDatabase.SaveAssetIfDirty(asset);
        }
    }
}
