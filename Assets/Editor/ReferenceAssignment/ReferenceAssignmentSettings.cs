using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace AbyssTogether.Editor
{
    public class ReferenceAssignmentSettings : ScriptableObject
    {
        public IReadOnlyCollection<string> CheckedAssemblies => checkedAssemblies;
        public Type OptionalAttribute => optionalAttribute == null ? null : optionalAttribute.GetClass();

        [SerializeField] private string[] checkedAssemblies = Array.Empty<string>();
        [SerializeField] private MonoScript optionalAttribute;
    }
}
