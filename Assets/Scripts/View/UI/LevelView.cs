using System;
using System.Collections.Generic;
using Cinemachine;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class LevelView : MonoBehaviour
{
    [SerializeField] private List<GameObject> levels;

    public event Action NodeHovered;
    public event Action NodeClicked;

    private Transform currentNode;
    private Vector3 currentNodeScale;
    private bool isNodeHovered = false;

    public void Show(int level)
    {
        for (int i = 0; i < level - 1; i++)
            levels[i].GetComponent<SpriteRenderer>().color = ColorService.Get(ColorKey.StateInactive);

        for (int i = level; i < levels.Count; i++)
            levels[i].SetActive(false);

        currentNode = levels[level - 1].transform;
        currentNodeScale = currentNode.localScale;

        MoveCartDestination(level);
    }

    void Update()
    {
        if (currentNode == null) return;

        bool hovered = IsCurrentNodeUnderMouse();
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
            Math.Max(levels[level - 1].transform.position.y - 800, -2180),
            destination.position.z
        );
        smoothPath.m_Waypoints[1] = destination;
    }

    private bool IsCurrentNodeUnderMouse()
    {
        if (EventSystem.current.IsPointerOverGameObject()) return false;

        Vector2 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        RaycastHit2D hit = Physics2D.Raycast(worldPos, Vector2.zero);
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
