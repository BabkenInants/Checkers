using UnityEngine;

public class Piece : MonoBehaviour
{
    public Color color;
    public Sprite queenSprite;
    [HideInInspector] public GridPos position;
    [HideInInspector] public bool isQueen;
    [HideInInspector] public bool isCaptured;
    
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
        if(position.row == (color == Color.White? 0 : 7) && !isQueen) Promote();
    }

    private void Promote()
    {
        isQueen = true;
        GetComponent<SpriteRenderer>().sprite = queenSprite;
    }
}
