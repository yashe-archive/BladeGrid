using RobustFSM.Base;
/// <summary>
/// This State handles the Idle Sequence
/// For MVP:
/// -Used for intermediate state between turns
/// -Used to Play the Idle Animation Clip
/// </summary>
public class IdleState : BState
{
    private CharcterView PlayerCharacter => ((CharacterFSM)SuperMachine).Owner;
    public override void Enter()
    {
        base.Enter();
        var playerCharacterAnimation = PlayerCharacter.GetComponent<CharacterAnimationHandler>();
        playerCharacterAnimation.PlayAnimation(AnimationType.Idle);
    }
}
