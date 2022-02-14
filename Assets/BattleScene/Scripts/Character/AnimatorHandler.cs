using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// Enum for all different AnimationTypes 
/// </summary>
public enum AnimationType
{
    Idle,
    Move,
    Hurt,
    Defend,
    Attack,
    Death,
}
/// <summary>
/// Used to define the logic to move character from position1 to position2 during an animation 
/// </summary>
public class AnimatorHandler : MonoBehaviour
{
    public static AnimatorHandler instance;

    private void Awake()
    {
        instance = this;
    }

    public IEnumerator MoveCharacterTo(Transform characterTransform, Vector3 from, Vector3 to, float duration,
        AnimationCurve moveCurve,
        float offsetCurveMultiplier, Action callback)
    {
        var timer = 0f;
        var prep = (to - from).normalized * offsetCurveMultiplier;
        prep = new Vector3(prep.y, -prep.x);

        var pos = Vector3.LerpUnclamped(from, to, moveCurve.Evaluate(0));

        characterTransform.position = pos + (prep);
        yield return null;

        while (timer < duration)
        {
            timer = Mathf.Min(timer + Time.deltaTime, duration);
            var t = timer / duration;

            pos = Vector3.LerpUnclamped(from, to, moveCurve.Evaluate(t));

            characterTransform.position = pos + (prep);
            yield return null;
        }
        
        callback();
    }
}
