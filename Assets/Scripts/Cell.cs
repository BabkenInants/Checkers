using UnityEngine;
using UnityEngine.EventSystems;

public class Cell : MonoBehaviour, IPointerDownHandler
{
    [HideInInspector] public Piece piece;
    public bool IsEmpty => piece == null;
    [HideInInspector] public GridPos position;
    [HideInInspector] public SpriteRenderer highlightSpriteRenderer;

    private void Awake()
    {
        if (highlightSpriteRenderer == null) 
            highlightSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void OnPointerDown(PointerEventData eventData) =>
        Events.RaiseOnCellPointerDown(this);
}
