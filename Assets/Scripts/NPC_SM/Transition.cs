using UnityEngine;

[CreateAssetMenu(menuName = "NPC_SM/Transition")]

public sealed class Transition : ScriptableObject
{
    public Decision Decision;
    public Base_NPC_State TrueState;
    public Base_NPC_State FalseState;


    public void Execute(NPC_SM stateMachine)
    {
        if (Decision.Decide(stateMachine) && !(TrueState is RemainInState))
            stateMachine.CurrentState = TrueState;
        else if (!(FalseState is RemainInState))
            stateMachine.CurrentState = FalseState;
    }
}
