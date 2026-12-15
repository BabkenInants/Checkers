using System;
using System.Collections;
using UnityEngine;

public class CameraAnimations : MonoBehaviour
{
    [SerializeField] private AnimationsSettings animationsSettings;
    private IEnumerator _rotationCoroutine;
    
    private void OnEnable() =>
        Events.OnTurnChanged += Rotate;

    private void OnDisable() =>
        Events.OnTurnChanged -= Rotate;

    private void Awake()
    {
        if (LevelOptions.Instance.IsBotGame)
        {
            if (LevelOptions.Instance.BotIsWhite)
                transform.rotation = Quaternion.Euler(0, 0, 180);
            enabled = false;
        }
    }

    private void Rotate(bool isWhitesTurn)
    {
        if(_rotationCoroutine != null) StopCoroutine(_rotationCoroutine);
        _rotationCoroutine = RotateAfterMoves(isWhitesTurn);
        StartCoroutine(_rotationCoroutine);
    }

    private IEnumerator RotateAfterMoves(bool isWhitesTurn)
    {
        yield return new WaitUntil(() => Piece.MovingCount == 0);
        yield return new WaitForSeconds(animationsSettings.coolDownAfterMove);
        yield return AnimationTools.RotateToAngleRoutine(transform, animationsSettings.boardRotationAnimationDuration, 
            isWhitesTurn ? 0 : 180, () => { _rotationCoroutine = null;});
    }
}