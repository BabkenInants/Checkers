using UnityEngine;
using UnityEngine.EventSystems;

public class BlackCell : MonoBehaviour, IPointerDownHandler
{
    [HideInInspector] public Piece piece;
    public bool IsEmpty => piece == null;
    [HideInInspector] public GridPos position;
    public SpriteRenderer cellHighlightSpriteRenderer;
    public GameObject moveHighlight;

    public void OnPointerDown(PointerEventData eventData) =>
        Events.RaiseOnCellPointerDown(this);
}
