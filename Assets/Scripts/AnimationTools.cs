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
}