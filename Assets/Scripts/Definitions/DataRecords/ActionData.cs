using System;
using UnityEngine;

namespace AbyssTogether.Definitions
{
    [Serializable]
    public class ActionData : ITableEntry<string>
    {
        public string key;
        public Sprite icon;

        public string Id => key;
    }
}
