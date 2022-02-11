using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterAnimationHandler : MonoBehaviour
{
    public AnimationCurve moveCurve;
    public float offsetMultiplier;
    public Animator chrAnimator;
    private IEnumerator _moveCharacterTo;
    
    private static readonly int Idle = Animator.StringToHash("IdleClip");
    private static readonly int Move = Animator.StringToHash("MoveClip");
    private static readonly int Hurt = Animator.StringToHash("HurtClip");
    private static readonly int Defend = Animator.StringToHash("DefendClip");
    private static readonly int Attack = Animator.StringToHash("AttackClip");
    private static readonly int Death = Animator.StringToHash("DeathClip");
    
    public void PlayAnimation(AnimationType animationType, Vector3 toPosition, Action callback)
    {
        var transformObj = transform;
        switch (animationType)
        {
            case AnimationType.Idle:
                chrAnimator.Play(Idle);
                break;
            case AnimationType.Move:
            {
                chrAnimator.Play(Move);
                _moveCharacterTo = AnimatorHandler.Instance.MoveCharacterTo(transformObj, transformObj.position,
                    toPosition,
                    0.1f, moveCurve, offsetMultiplier,
                    callback);
                StartCoroutine(_moveCharacterTo);
                PlayAnimation(AnimationType.Idle, new Vector3(), () => { });
                break;
            }
            case AnimationType.Hurt:
                chrAnimator.Play(Hurt);
                break;
            case AnimationType.Defend:
                chrAnimator.Play(Defend);
                break;
            case AnimationType.Attack:
            {
                _moveCharacterTo = AnimatorHandler.Instance.MoveCharacterTo(transformObj, transformObj.position,
                    toPosition, 1.7f, moveCurve, offsetMultiplier,
                    callback);
                StartCoroutine(_moveCharacterTo);
                chrAnimator.Play(Attack);
                break;
            }
            case AnimationType.Death:
                chrAnimator.Play(Death);
                break;
            default:
                throw new ArgumentOutOfRangeException(nameof(animationType), animationType, null);
        }
    }
}
