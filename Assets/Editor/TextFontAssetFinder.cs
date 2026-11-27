using System.Collections.Generic;
using System.Linq;
using TMPro;

namespace AbyssTogether.Editor
{
    public static class TextFontAssetFinder
    {
        public static IReadOnlyList<TMP_FontAsset> FindAllInBuildScenes()
        {
            var used = AssetRepository.FindAllInBuildScenes<TMP_FontAsset>().ToList();
            var fallbacks = used.SelectMany(fontAsset => fontAsset.fallbackFontAssetTable);
            return used.Except(fallbacks).ToList();
        }
    }
}
