using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterAnimationHandler : MonoBehaviour
{
    public AnimationCurve moveCurve;
    public float offsetMultiplier;
    public Animator chrAnimator;
    public IEnumerator moveCharacterTo;
    public void PlayAnimation(AnimationType animationType, Vector3 toPosition, Action callback)
    {
        var transform1 = transform;
        switch (animationType)
        {
            case AnimationType.Idle:
                chrAnimator.Play("IdleClip");
                break;
            case AnimationType.Move:
                chrAnimator.Play("MoveClip");
                moveCharacterTo = AnimatorHandler.Instance.MoveCharacterTo(transform1, transform1.position, toPosition,
                    0.1f, moveCurve, offsetMultiplier,
                    callback);
                StartCoroutine(moveCharacterTo);
                PlayAnimation(AnimationType.Idle, new Vector3(), () => { });
                break;
            case AnimationType.Hurt:
                chrAnimator.Play("HurtClip");
                break;
            case AnimationType.Defend:
                chrAnimator.Play("DefendClip");
                break;
            case AnimationType.Attack:
                 moveCharacterTo = AnimatorHandler.Instance.MoveCharacterTo(transform1, transform1.position, toPosition,
                     1.7f, moveCurve, offsetMultiplier,
                    callback);
                StartCoroutine(moveCharacterTo);
                chrAnimator.Play("AttackClip");
                break;
            case AnimationType.Death:
                chrAnimator.Play("DeathClip");
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(animationType), animationType, null);
        }
    }
}
