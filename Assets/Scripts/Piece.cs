using UnityEngine;

public class Piece : MonoBehaviour
{
    public Color color;
    public bool isQueen;
    public GridPos position;
    
    public enum Color
    {
        White, Black
    }
}
