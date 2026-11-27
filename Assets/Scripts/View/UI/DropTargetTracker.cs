using System;
using AbyssTogether.Keys;
using UnityEngine;

namespace AbyssTogether.View
{
    // Follows the drop target under a dragged item and keeps it highlighted while it can take the item.
    public class DropTargetTracker
    {
        private readonly Func<TargetKey, IDropTarget, bool> canDrop;
        private readonly Action<TargetKey, IDropTarget, bool> highlight;
        private IDropTarget hovered;

        public DropTargetTracker(Func<TargetKey, IDropTarget, bool> canDrop, Action<TargetKey, IDropTarget, bool> highlight)
        {
            this.canDrop = canDrop;
            this.highlight = highlight;
        }

        public void Follow(Canvas canvas, TargetKey targetKey)
        {
            var target = DropTargetFinder.Find(canvas);
            if (target == hovered) return;

            if (hovered != null)
                highlight(targetKey, hovered, false);

            hovered = target;

            if (canDrop(targetKey, hovered))
                highlight(targetKey, hovered, true);
        }

        public bool CanDrop(TargetKey targetKey) => canDrop(targetKey, hovered);

        // Ends the drag: removes the highlight and returns the target the item was over, if any.
        public IDropTarget Release(TargetKey targetKey)
        {
            var target = hovered;
            if (target != null)
                highlight(targetKey, target, false);

            hovered = null;
            return target;
        }
    }
}
