using UnityEngine;
using UnityEngine.EventSystems;

public class WhiteCell : MonoBehaviour, IPointerDownHandler
{
    public void OnPointerDown(PointerEventData eventData) => Events.RaiseOnWhiteCellPointerDown();
}