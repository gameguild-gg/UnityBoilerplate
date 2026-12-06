using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(menuName = "NPC_SM/Actions/Chase")]

public class ChaseAction : FSMAction
{
    public override void Execute(NPC_SM stateMachine)
    {
        /*
        var navMeshAgent = stateMachine.GetComponent<NavMeshAgent>();
        var enemySightSensor = stateMachine.GetComponent<EnemySightSensor>();
        navMeshAgent.SetDestination(enemySightSensor.Player.position);
        */
    }
}