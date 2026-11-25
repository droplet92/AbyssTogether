using System.Collections.Generic;
using System.Linq;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public class FontCoverageValidator : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        var missing = FindMissing(TextCharacterCollector.Collect(includeScenes: false)).ToList();
        if (missing.Count > 0)
            throw new BuildFailedException("Characters missing from font assets. Run Tools/Rebuild Font Atlases.\n" + string.Join("\n", missing));
    }

    private static IEnumerable<string> FindMissing(string characters)
    {
        foreach (var chain in FontFallbackChains.Load())
        {
            var missing = characters.Where(c => !chain.Any(font => font.characterLookupTable.ContainsKey(c))).ToArray();
            if (missing.Length > 0)
                yield return $"{chain[0].name}: {new string(missing)}";
        }
    }
}
