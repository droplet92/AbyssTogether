using System;
using UnityEngine;

[Serializable]
public class ColorData : IKeyed<ColorKey>
{
    public ColorKey key;
    public Color value;

    public ColorKey Key => key;
}
