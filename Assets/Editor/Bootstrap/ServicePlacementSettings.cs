using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace AbyssTogether.Editor
{
    public class ServicePlacementSettings : ScriptableObject
    {
        public IReadOnlyList<Type> ServiceTypes => services.Select(script => script == null ? null : script.GetClass()).ToList();

        [SerializeField] private MonoScript[] services = Array.Empty<MonoScript>();
    }
}
