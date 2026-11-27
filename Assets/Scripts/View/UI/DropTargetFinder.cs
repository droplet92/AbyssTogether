using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace AbyssTogether.View
{
    public static class DropTargetFinder
    {
        public static IDropTarget Find(Canvas canvas)
        {
            var pointerData = new PointerEventData(EventSystem.current)
            {
                position = Input.mousePosition
            };
            var results = new List<RaycastResult>();
            canvas.GetComponent<GraphicRaycaster>().Raycast(pointerData, results);

            foreach (var result in results)
            {
                var target = result.gameObject.GetComponentInParent<IDropTarget>();
                if (target != null)
                    return target;
            }
            return null;
        }
    }
}
