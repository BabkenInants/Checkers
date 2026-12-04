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

    public void MovePiece(BlackCell previousBlackCell, BlackCell newBlackCell)
    {
        previousBlackCell.piece = null;
        newBlackCell.piece = this;
        position = newBlackCell.position;
        transform.position = newBlackCell.transform.position;
        if(position.row == (color == Color.White? 0 : 7) && !isQueen) Promote();
    }

    public void Promote()
    {
        isQueen = true;
        if(color == Color.Black) transform.rotation = Quaternion.Euler(0, 0, 180);
        GetComponent<SpriteRenderer>().sprite = queenSprite;
    }

    public void BecomeCaptured()
    {
        var spr = GetComponent<SpriteRenderer>();
        var temp = GetComponent<SpriteRenderer>().color;
        temp.a = .5f;
        spr.color = temp;
        isCaptured = true;
    }

}
