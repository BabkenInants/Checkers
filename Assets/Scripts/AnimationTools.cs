using System;
using System.Collections;
using UnityEngine;

public static class AnimationTools
{
    public static IEnumerator RotateToAngleRoutine(Transform transform, float duration, float targetAngle, Action callback = null)
    {
        var elapsedTime = 0f;
        Quaternion startRot = transform.rotation;
        Quaternion targetRot = Quaternion.Euler(0f, 0f, targetAngle);
        while (elapsedTime < duration)
        {
            transform.rotation = Quaternion.Lerp(startRot, targetRot, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.rotation = targetRot;
        callback?.Invoke();
    }

    public static IEnumerator MoveToPositionRoutine(Transform transform, float duration, Vector3 targetPosition, Action callback = null)
    {
        var elapsedTime = 0f;
        Vector3 startPosition = transform.position;
        while (elapsedTime < duration)
        {
            transform.position = Vector3.Lerp(startPosition, targetPosition, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPosition;
        callback?.Invoke();
    }
}