using System.Collections;
using UnityEngine;

public class Piece : MonoBehaviour
{
    public AnimationsSettings animationsSettings;
    public Color color;
    public Sprite queenSprite;
    [HideInInspector] public GridPos position;
    [HideInInspector] public bool isQueen;
    [HideInInspector] public bool isCaptured;
    private IEnumerator _rotationCoroutine;
    private SpriteRenderer _spriteRenderer;
    private bool _canRotatePiece;
    private int _rotationAfterPromotion;
    public static int MovingCount;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetStatics() => MovingCount = 0;
    
    public enum Color
    {
        White, Black
    }

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _canRotatePiece = !LevelOptions.Instance.IsBotGame;
        if (LevelOptions.Instance.IsBotGame && LevelOptions.Instance.BotIsWhite)
            _rotationAfterPromotion = 180;
    }

    private void OnEnable() =>
        Events.OnTurnChanged += Rotate;

    private void OnDisable() =>
        Events.OnTurnChanged -= Rotate;

    private void Rotate(bool isWhitesTurn)
    {
        if (!isQueen || !_canRotatePiece) return;
        if (_rotationCoroutine != null) StopCoroutine(_rotationCoroutine);
        _rotationCoroutine = RotateAfterMoves(isWhitesTurn);
        StartCoroutine(_rotationCoroutine);
    }

    private IEnumerator RotateAfterMoves(bool isWhitesTurn)
    {
        yield return new WaitUntil(() => MovingCount == 0);
        yield return new WaitForSeconds(animationsSettings.coolDownAfterMove);
        yield return AnimationTools.RotateToAngleRoutine(transform, animationsSettings.boardRotationAnimationDuration, 
            isWhitesTurn ? 0 : 180, () => { _rotationCoroutine = null;});
    }

    public void MovePiece(Cell previousCell, Cell newCell)
    {
        previousCell.piece = null;
        newCell.piece = this;
        position = newCell.position;
        _spriteRenderer.sortingOrder++;
        MovingCount++;
        StartCoroutine(AnimationTools.MoveToPositionRoutine(transform, animationsSettings.moveAnimationDuration, 
            newCell.transform.position, () => { _spriteRenderer.sortingOrder--; MovingCount--; }));
        if(position.row == (color == Color.White? 0 : 7) && !isQueen) Promote();
    }

    public void Promote()
    {
        isQueen = true;
        if((color == Color.Black && !LevelOptions.Instance.IsBotGame)||
           (LevelOptions.Instance.IsBotGame && LevelOptions.Instance.BotIsWhite)) transform.rotation = Quaternion.Euler(0, 0, 180);
        _spriteRenderer.sprite = queenSprite;
    }

    public void BecomeCaptured()
    {
        var spr = _spriteRenderer;
        var temp = _spriteRenderer.color;
        temp.a = animationsSettings.capturedPieceAlpha;
        spr.color = temp;
        isCaptured = true;
    }

    public void Delete()
    {
        var tempColor = _spriteRenderer.color;
        tempColor.a = 0f;
        StartCoroutine(Themes.ThemeTools.SetSpriteRendererColor(_spriteRenderer, 
            _spriteRenderer.color, tempColor, animationsSettings.pieceDeletionAnimationDuration, 
            () => { Destroy(gameObject); }));
    }
}
