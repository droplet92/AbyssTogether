using System;
using AbyssTogether.Keys;
using UnityEngine;

namespace AbyssTogether.Definitions
{
    [Serializable]
    public class ColorData : IKeyed<ColorKey>
    {
        public ColorKey key;
        public Color value;

        public ColorKey Key => key;
    }
}
