using System;
using System.Collections.Generic;
using AbyssTogether.Keys;
using Cinemachine;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace AbyssTogether.View
{
    public class LevelView : MonoBehaviour
    {
        // The camera cart stops this far below the current node, but never below the bottom of the map.
        private const float CartOffsetBelowNode = 800f;
        private const float CartLowestY = -2180f;

        [SerializeField] private List<GameObject> levels;

        public event Action NodeHovered;
        public event Action NodeClicked;

        private Transform currentNode;
        private Vector3 currentNodeScale;
        private bool isNodeHovered = false;

        public void Show(int level)
        {
            for (var i = 0; i < level - 1; i++)
                levels[i].GetComponent<SpriteRenderer>().color = ColorService.Get(ColorKey.StateInactive);

            for (var i = level; i < levels.Count; i++)
                levels[i].SetActive(false);

            currentNode = levels[level - 1].transform;
            currentNodeScale = currentNode.localScale;

            MoveCartDestination(level);
        }

        void Update() => TrackPointer();

        private void TrackPointer()
        {
            if (currentNode == null) return;

            var hovered = IsCurrentNodeUnderMouse();
            if (hovered != isNodeHovered)
                SetNodeHovered(hovered);

            if (hovered && Input.GetMouseButtonUp(0))
                NodeClicked?.Invoke();
        }

        private void MoveCartDestination(int level)
        {
            var smoothPath = GetComponent<CinemachineSmoothPath>();
            var destination = smoothPath.m_Waypoints[1];

            destination.position = new Vector3
            (
                destination.position.x,
                Math.Max(levels[level - 1].transform.position.y - CartOffsetBelowNode, CartLowestY),
                destination.position.z
            );
            smoothPath.m_Waypoints[1] = destination;
        }

        private bool IsCurrentNodeUnderMouse()
        {
            if (EventSystem.current.IsPointerOverGameObject()) return false;

            Vector2 worldPoint = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            var hit = Physics2D.Raycast(worldPoint, Vector2.zero);
            return hit.collider != null && hit.collider.transform == currentNode;
        }

        private void SetNodeHovered(bool hovered)
        {
            isNodeHovered = hovered;
            currentNode.DOScale(hovered ? currentNodeScale * 1.2f : currentNodeScale, 0.15f);

            if (hovered)
                NodeHovered?.Invoke();
        }
    }
}
