using System;
using AbyssTogether.Keys;
using UnityEngine;

namespace AbyssTogether.Definitions
{
    [Serializable]
    public class ColorData : ITableEntry<ColorKey>
    {
        public ColorKey key;
        public Color value;

        public ColorKey Id => key;
    }
}
