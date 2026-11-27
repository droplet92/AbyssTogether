using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public static class DropTargetFinder
    {
        private static readonly List<RaycastResult> Results = new List<RaycastResult>();

        public static IDropTarget Find(Canvas canvas, Vector2 screenPosition)
        {
            var pointerData = new PointerEventData(EventSystem.current)
            {
                position = screenPosition
            };
            Results.Clear();
            canvas.GetComponent<GraphicRaycaster>().Raycast(pointerData, Results);

            foreach (var result in Results)
            {
                var target = result.gameObject.GetComponentInParent<IDropTarget>();
                if (target != null)
                    return target;
            }
            return null;
        }
    }
}
