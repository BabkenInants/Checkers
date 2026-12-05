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
    private float _animationDuration = .2f;
    private SpriteRenderer _spriteRenderer;
    
    public enum Color
    {
        White, Black
    }

    private void Awake() =>
        _spriteRenderer = GetComponent<SpriteRenderer>();

    private void OnEnable() =>
        Events.OnTurnChanged += Rotate;

    private void OnDisable() =>
        Events.OnTurnChanged -= Rotate;

    private void Rotate(bool isWhitesTurn)
    {
        if (!isQueen) return;
        if (_rotationCoroutine != null) StopCoroutine(_rotationCoroutine);
        _rotationCoroutine = AnimationTools.RotateToAngleRoutine(transform, _animationDuration, 
            isWhitesTurn ? 0 : 180, () => { _rotationCoroutine = null;});
        StartCoroutine(_rotationCoroutine);
    }

    public void MovePiece(Cell previousCell, Cell newCell)
    {
        previousCell.piece = null;
        newCell.piece = this;
        position = newCell.position;
        _spriteRenderer.sortingOrder++;
        StartCoroutine(AnimationTools.MoveToPositionRoutine(transform, .3f, newCell.transform.position,
            () => { _spriteRenderer.sortingOrder--;}));
        if(position.row == (color == Color.White? 0 : 7) && !isQueen) Promote();
    }

    public void Promote()
    {
        isQueen = true;
        if(color == Color.Black) transform.rotation = Quaternion.Euler(0, 0, 180);
        _spriteRenderer.sprite = queenSprite;
    }

    public void BecomeCaptured()
    {
        var spr = _spriteRenderer;
        var temp = _spriteRenderer.color;
        temp.a = .5f;
        spr.color = temp;
        isCaptured = true;
    }

    public void Delete()
    {
        var tempColor = _spriteRenderer.color;
        tempColor.a = 0f;
        StartCoroutine(Themes.ThemeTools.SetSpriteRendererColor(_spriteRenderer, _spriteRenderer.color, tempColor, .4f,
            () => { Destroy(gameObject); }));
    }
}
