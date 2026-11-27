using System;
using AbyssTogether.Definitions;
using AbyssTogether.Keys;
using UnityEngine;

namespace AbyssTogether.View
{
    [CreateAssetMenu(fileName = "ColorTable", menuName = "Abyss Together/Color Table")]
    public class ColorTable : Table<ColorData>
    {
        void OnValidate() => AddMissingColors();

        private void AddMissingColors()
        {
            foreach (ColorKey color in Enum.GetValues(typeof(ColorKey)))
                if (color != ColorKey.None && !items.Exists(row => row.key == color))
                    items.Add(new ColorData { key = color, value = Color.magenta });
        }
    }
}
