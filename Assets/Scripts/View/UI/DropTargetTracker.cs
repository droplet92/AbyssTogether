using System;
using UnityEngine;

namespace AbyssTogether.View
{
    // Follows the drop target under a dragged item and keeps it highlighted while it can take the item.
    public class DropTargetTracker
    {
        private readonly Func<string, IDropTarget, bool> canDrop;
        private readonly Action<string, IDropTarget, bool> highlight;
        private IDropTarget hovered;

        public DropTargetTracker(Func<string, IDropTarget, bool> canDrop, Action<string, IDropTarget, bool> highlight)
        {
            this.canDrop = canDrop;
            this.highlight = highlight;
        }

        public void Follow(Canvas canvas, string targetType)
        {
            var target = DropTargetFinder.Find(canvas);
            if (target == hovered) return;

            if (hovered != null)
                highlight(targetType, hovered, false);

            hovered = target;

            if (canDrop(targetType, hovered))
                highlight(targetType, hovered, true);
        }

        public bool CanDrop(string targetType) => canDrop(targetType, hovered);

        // Ends the drag: removes the highlight and returns the target the item was over, if any.
        public IDropTarget Release(string targetType)
        {
            var target = hovered;
            if (target != null)
                highlight(targetType, target, false);

            hovered = null;
            return target;
        }
    }
}
