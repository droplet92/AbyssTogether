using System.Collections.Generic;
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

            var outdated = FindOutdatedStyles(sheet);
            foreach (var (style, opening) in outdated)
                WriteOpening(style, opening);

            if (outdated.Any())
                AssetRepository.Save(sheet);
        }

        private static List<(TMP_Style style, string opening)> FindOutdatedStyles(TMP_StyleSheet sheet)
        {
            var outdated = new List<(TMP_Style style, string opening)>();
            foreach (var (styleName, color) in Styles)
            {
                var style = sheet.GetStyle(styleName);
                if (style == null)
                {
                    Fail($"Style sheet has no style {styleName}");
                    return new List<(TMP_Style style, string opening)>();
                }

                var opening = FormatOpeningTag(color);
                if (style.styleOpeningDefinition != opening)
                    outdated.Add((style, opening));
            }
            return outdated;
        }

        private static string FormatOpeningTag(ColorKey color) => $"<color=#{ColorUtility.ToHtmlStringRGB(ColorService.Get(color))}>";

        private static void WriteOpening(TMP_Style style, string opening)
        {
            OpeningDefinition.SetValue(style, opening);
            style.RefreshStyle();
        }

        private static void Fail(string message)
        {
            if (BuildPipeline.isBuildingPlayer) throw new BuildFailedException(message);
            Debug.LogError(message);
        }
    }
}
