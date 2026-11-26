using UnityEngine;

public class Piece : MonoBehaviour
{
    public Color color;
    public bool isQueen;
    public GridPos position;
    public bool isCaptured;
    
    public enum Color
    {
        White, Black
    }

    public void MovePiece(Cell previousCell, Cell newCell)
    {
        previousCell.piece = null;
        newCell.piece = this;
        position = newCell.position;
        transform.position = newCell.transform.position;
    }
}
