using System.Collections;
using UnityEngine;

public class CameraAnimations : MonoBehaviour
{
    [SerializeField] private float animationDuration = .5f;
    private IEnumerator _rotationCoroutine;
    
    private void OnEnable() =>
        Events.OnTurnChanged += Rotate;

    private void OnDisable() =>
        Events.OnTurnChanged -= Rotate;
    
    private void Rotate(bool isWhitesTurn)
    {
        if(_rotationCoroutine != null) StopCoroutine(_rotationCoroutine);
        _rotationCoroutine = AnimationTools.RotateToAngleRoutine(transform, animationDuration, 
            isWhitesTurn ? 0 : 180, () => { _rotationCoroutine = null;});
        StartCoroutine(_rotationCoroutine);
    }
}