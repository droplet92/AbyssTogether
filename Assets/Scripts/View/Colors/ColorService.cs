using System.Collections.Generic;
using AbyssTogether.Definitions;
using AbyssTogether.Keys;
using UnityEngine;

namespace AbyssTogether.View
{
    [DefaultExecutionOrder(-1000)]
    public class ColorService : MonoBehaviour
    {
        public static ColorService Instance { get; private set; }

        [SerializeField] private ColorTable table;

        private readonly Dictionary<ColorKey, Color> colors = new Dictionary<ColorKey, Color>();

        void Awake() => Register();

        public static Color Get(ColorKey color)
        {
            if (TryFind(color, out var value)) return value;
            Debug.LogError($"ColorTable has no color for {color}");
            return Color.magenta;
        }

        public static Color Get(ColorKey color, float alpha)
        {
            var value = Get(color);
            value.a = alpha;
            return value;
        }

        private void Register()
        {
            if (Instance != null)
                throw new System.InvalidOperationException("ColorService is already registered.");

            Instance = this;
            DontDestroyOnLoad(gameObject);
            foreach (var row in table.Items) colors[row.key] = row.value;
        }

#if UNITY_EDITOR
        private static ColorTable editorTable;

        private static ColorTable LoadEditorTable()
        {
            var guids = UnityEditor.AssetDatabase.FindAssets("t:ColorTable");
            if (guids.Length == 0)
                throw new System.InvalidOperationException("The project has no ColorTable asset.");

            return UnityEditor.AssetDatabase.LoadAssetAtPath<ColorTable>(UnityEditor.AssetDatabase.GUIDToAssetPath(guids[0]));
        }
#endif

        private static bool TryFind(ColorKey color, out Color value)
        {
            if (Instance != null) return Instance.colors.TryGetValue(color, out value);
#if UNITY_EDITOR
            // Inspector previews and editor tools run without the bootstrap scene.
            if (editorTable == null)
                editorTable = LoadEditorTable();

            foreach (var row in editorTable.Items)
            {
                if (row.key != color)
                    continue;

                value = row.value;
                return true;
            }
            value = default;
            return false;
#else
            throw new System.InvalidOperationException("ColorService is not running; start from the bootstrap scene.");
#endif
        }
    }
}
