using System.Linq;
using System.Reflection;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public class StyleSheetColorWriter : AssetPostprocessor, IPreprocessBuildWithReport
{
    private static readonly (string style, ColorKey color)[] Styles =
    {
        ("Accent", ColorKey.Accent),
        ("Positive", ColorKey.StatusPositive),
        ("ValueNeutral", ColorKey.TextValueNeutral),
    };

    private static readonly FieldInfo OpeningDefinition = typeof(TMP_Style).GetField("m_OpeningDefinition", BindingFlags.Instance | BindingFlags.NonPublic);

    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report) => Apply();

    private static void OnPostprocessAllAssets(string[] imported, string[] deleted, string[] moved, string[] movedFrom)
    {
        if (imported.Any(IsColorTable)) Apply();
    }

    private static bool IsColorTable(string path)
    {
        var type = AssetDatabase.GetMainAssetTypeAtPath(path);
        return type == typeof(ColorTable);
    }

    public static void Apply()
    {
        var sheet = TMP_Settings.defaultStyleSheet;
        bool changed = false;
        foreach (var (styleName, color) in Styles)
        {
            var style = sheet.GetStyle(styleName);
            if (style == null) throw new BuildFailedException($"Style sheet has no style {styleName}");

            var opening = $"<color=#{ColorUtility.ToHtmlStringRGB(ColorService.Get(color))}>";
            if (style.styleOpeningDefinition == opening) continue;

            OpeningDefinition.SetValue(style, opening);
            style.RefreshStyle();
            changed = true;
        }
        if (!changed) return;
        EditorUtility.SetDirty(sheet);
        AssetDatabase.SaveAssetIfDirty(sheet);
    }
}
