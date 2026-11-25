using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEditor;

public static class FontFallbackChains
{
    public static IEnumerable<IReadOnlyList<TMP_FontAsset>> Load()
    {
        return Paths.Select(chain => (IReadOnlyList<TMP_FontAsset>)chain.Select(AssetDatabase.LoadAssetAtPath<TMP_FontAsset>).ToList());
    }

    private static readonly string[][] Paths =
    {
        new[] { "Assets/Resources/Fonts/WavvePADO-Regular.asset", "Assets/Resources/Fonts/MPLUS2-Bold.asset" },
        new[] { "Assets/Resources/Fonts/WavvePADO-Regular-SDF.asset", "Assets/Resources/Fonts/MPLUS2-Bold-SDF.asset" },
    };
}
