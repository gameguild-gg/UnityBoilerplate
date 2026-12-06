using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "NPC_SM/State")]

public sealed class State : Base_NPC_State
{
    public List<FSMAction> Action = new List<FSMAction>();
    public List<Transition> Transitions = new List<Transition>();

    public override void Execute(NPC_SM machine)
    {
        foreach (var action in Action)
            action.Execute(machine);

        foreach (var transition in Transitions)
            transition.Execute(machine);
    }
}