using System;
using System.Collections.Generic;
using UnityEngine;

namespace AbyssTogether.Editor
{
    public class TextCharacterSettings : ScriptableObject
    {
        public IReadOnlyList<string> DataFolders => dataFolders;
        public IReadOnlyList<string> PrefabFolders => prefabFolders;

        [SerializeField] private string[] dataFolders = Array.Empty<string>();
        [SerializeField] private string[] prefabFolders = Array.Empty<string>();
    }
}
