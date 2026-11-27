using System;
using AbyssTogether.Keys;
using UnityEngine;

namespace AbyssTogether.View
{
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

        public void Follow(Canvas canvas, Vector2 screenPosition, TargetKey targetKey)
        {
            var target = DropTargetFinder.Find(canvas, screenPosition);
            if (target == hovered) return;

            if (hovered != null)
                highlight(targetKey, hovered, false);

            hovered = target;

            if (canDrop(targetKey, hovered))
                highlight(targetKey, hovered, true);
        }

        public bool CanDrop(TargetKey targetKey) => canDrop(targetKey, hovered);

        // Removes the highlight and returns the target the item was dropped on, if any.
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
