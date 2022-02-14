using System;
using System.Collections;
using UnityEngine;
/// <summary>
/// Handles the Character Animations
/// For MVP:
/// -Play the selected clip for the charcter
/// -return callback when done
/// -Animations clips added
///  *Idle
///  *Move
///  *Hurt
///  *Defend
///  *Attack
///  *Death
/// - Only Idle,Move and Attack clips are used in MVP
/// </summary>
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
    
    public void PlayAnimation(AnimationType animationType, Vector3 toPosition = new Vector3(), Action callback = null)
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
                _moveCharacterTo = AnimatorHandler.instance.MoveCharacterTo(transformObj, transformObj.position,
                    toPosition,
                    0.1f, moveCurve, offsetMultiplier,
                    callback);
                StartCoroutine(_moveCharacterTo);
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
                _moveCharacterTo = AnimatorHandler.instance.MoveCharacterTo(transformObj, transformObj.position,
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
