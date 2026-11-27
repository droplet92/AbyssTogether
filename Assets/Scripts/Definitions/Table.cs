using System.Collections.Generic;
using UnityEngine;

namespace AbyssTogether.Definitions
{
    public abstract class Table<T> : ScriptableObject
    {
        [SerializeField] protected List<T> items = new List<T>();

        public IReadOnlyList<T> Items => items;
    }
}
