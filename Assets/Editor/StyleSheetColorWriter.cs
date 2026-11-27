using System.Linq;
using System.Reflection;
using AbyssTogether.Keys;
using AbyssTogether.View;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AbyssTogether.Editor
{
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

        private static bool IsColorTable(string path) => AssetRepository.IsOfType<ColorTable>(path);

        public static void Apply()
        {
            var sheet = TMP_Settings.defaultStyleSheet;
            if (sheet == null || OpeningDefinition == null)
            {
                Fail("TMP default style sheet or TMP_Style.m_OpeningDefinition is missing.");
                return;
            }

            var changed = false;
            foreach (var (styleName, color) in Styles)
            {
                var style = sheet.GetStyle(styleName);
                if (style == null)
                {
                    Fail($"Style sheet has no style {styleName}");
                    return;
                }

                var opening = $"<color=#{ColorUtility.ToHtmlStringRGB(ColorService.Get(color))}>";
                if (style.styleOpeningDefinition == opening) continue;

                OpeningDefinition.SetValue(style, opening);
                style.RefreshStyle();
                changed = true;
            }
            if (changed)
                AssetRepository.Save(sheet);
        }

        private static void Fail(string message)
        {
            if (BuildPipeline.isBuildingPlayer) throw new BuildFailedException(message);
            Debug.LogError(message);
        }
    }
}
