using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;

namespace AbyssTogether.View
{
    public static class TooltipDisplay
    {
        private class Shown
        {
            public GameObject instance;
            public Object owner;
        }

        private static readonly Dictionary<GameObject, Shown> ShownByPrefab = new Dictionary<GameObject, Shown>();

        public static void ShowItem(Object owner, GameObject prefab, Transform parent, Vector3 localPosition, LocalizedString name, LocalizedString description)
            => Show<ItemTooltip>(owner, prefab, parent, localPosition + ItemTooltip.Offset).Show(name, description);
        public static void ShowBuff(Object owner, GameObject prefab, Transform parent, Vector3 localPosition, int attack, int defense)
            => Show<BuffTooltip>(owner, prefab, parent, localPosition + BuffTooltip.Offset).Show(attack, defense);

        private static T Show<T>(Object owner, GameObject prefab, Transform parent, Vector3 localPosition) where T : Component
        {
            if (!ShownByPrefab.TryGetValue(prefab, out var shown) || shown.instance == null)
            {
                shown = new Shown { instance = Object.Instantiate(prefab, parent) };
                ShownByPrefab[prefab] = shown;
            }
            shown.instance.transform.SetParent(parent, false);
            shown.instance.transform.localPosition = localPosition;
            shown.instance.SetActive(true);
            shown.owner = owner;
            return shown.instance.GetComponent<T>();
        }

        // Only the widget that showed the tooltip may hide it; another widget hiding it every frame
        // (an item slot of a fallen member does) must not close a tooltip it does not own.
        public static void Hide(Object owner, GameObject prefab)
        {
            if (ShownByPrefab.TryGetValue(prefab, out var shown) && shown.instance != null && shown.owner == owner)
                shown.instance.SetActive(false);
        }
    }
}
