using UnityEngine;

public class Cell : MonoBehaviour
{
    public Piece piece;
    public bool IsEmpty => piece == null;
}
