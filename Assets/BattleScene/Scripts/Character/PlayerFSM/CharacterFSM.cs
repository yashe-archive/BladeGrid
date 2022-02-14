using Assets.RobustFSM.Mono;
/// <summary>
/// Finite State Machine for the Character GameObject
/// For MVP:
/// -MoveState - For Movement
/// -AttackState - For Attack
/// -IdleState - For Idle
/// </summary>
public class CharacterFSM : MonoFSM<CharcterView>
{
    public override void AddStates()
    {
        base.AddStates();
        
        AddState<MoveState>();
        AddState<AttackState>();
        AddState<IdleState>();
        
        SetInitialState<IdleState>();
    }
}
