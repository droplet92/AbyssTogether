using System;
using UnityEngine;

namespace AbyssTogether.Definitions
{
    [Serializable]
    public class ActionData : IKeyed<string>
    {
        public string key;
        public Sprite icon;

        public string Key => key;
    }
}
