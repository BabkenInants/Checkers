using System.Collections;
using UnityEngine;

public class Piece : MonoBehaviour
{
    public Color color;
    public Sprite queenSprite;
    [HideInInspector] public GridPos position;
    [HideInInspector] public bool isQueen;
    [HideInInspector] public bool isCaptured;
    private IEnumerator _rotationCoroutine;
    private float animationDuration = .2f;
    
    public enum Color
    {
        White, Black
    }

    private void OnEnable() =>
        Events.OnTurnChanged += Rotate;

    private void OnDisable() =>
        Events.OnTurnChanged -= Rotate;

    private void Rotate(bool isWhitesTurn)
    {
        if (!isQueen) return;
        if (_rotationCoroutine != null) StopCoroutine(_rotationCoroutine);
        _rotationCoroutine = AnimationTools.RotateToAngleRoutine(transform, animationDuration, 
            isWhitesTurn ? 0 : 180, () => { _rotationCoroutine = null;});
        StartCoroutine(_rotationCoroutine);
    }

    public void MovePiece(Cell previousCell, Cell newCell)
    {
        previousCell.piece = null;
        newCell.piece = this;
        position = newCell.position;
        transform.position = newCell.transform.position;
        if(position.row == (color == Color.White? 0 : 7) && !isQueen) Promote();
    }

    public void Promote()
    {
        isQueen = true;
        GetComponent<SpriteRenderer>().sprite = queenSprite;
    }
}
