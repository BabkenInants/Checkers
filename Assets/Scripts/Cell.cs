using UnityEngine;
using UnityEngine.EventSystems;

public class Cell : MonoBehaviour, IPointerDownHandler
{
    public Piece piece;
    public bool IsEmpty => piece == null;
    public SpriteRenderer highlightSpriteRenderer;

    private void Awake()
    {
        if (highlightSpriteRenderer == null) 
            highlightSpriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (piece == null) return;
        Events.RaiseOnCellPointerDown(piece);
    }
}
