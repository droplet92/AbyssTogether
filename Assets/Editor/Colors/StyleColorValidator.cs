using System.Collections.Generic;
using System.Linq;
using AbyssTogether.Keys;
using AbyssTogether.View;
using TMPro;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace AbyssTogether.Editor
{
    public class StyleColorValidator : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;

        public void OnPreprocessBuild(BuildReport report)
        {
            try
            {
                Validate();
            }
            catch (System.Exception exception)
            {
                throw new BuildFailedException(exception);
            }
        }

        private static readonly (string style, ColorKey color)[] Styles =
        {
            ("Accent", ColorKey.Accent),
            ("Positive", ColorKey.StatusPositive),
            ("ValueNeutral", ColorKey.TextValueNeutral),
        };

        private static void Validate()
        {
            var sheet = TMP_Settings.defaultStyleSheet;
            if (sheet == null)
                throw new System.InvalidOperationException("TMP Settings has no default style sheet.");

            var mismatches = FindMismatches(sheet);
            if (mismatches.Any())
                throw new System.InvalidOperationException(Describe(mismatches));
        }

        private static List<(string style, string expected)> FindMismatches(TMP_StyleSheet sheet)
        {
            var mismatches = new List<(string style, string expected)>();
            foreach (var (styleName, color) in Styles)
            {
                var expected = FormatOpeningTag(color);
                var style = sheet.GetStyle(styleName);
                if (style == null || style.styleOpeningDefinition != expected)
                    mismatches.Add((styleName, expected));
            }
            return mismatches;
        }

        private static string FormatOpeningTag(ColorKey color) => $"<color=#{ColorUtility.ToHtmlStringRGB(ColorService.Get(color))}>";

        private static string Describe(IEnumerable<(string style, string expected)> mismatches)
        {
            const string header = "TMP style colors differ from the ColorTable. Add or fix these styles in the default style sheet:";
            var lines = mismatches.Select(mismatch => $"{mismatch.style}: {mismatch.expected}");
            return header + "\n" + string.Join("\n", lines);
        }
    }
}
