using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

[CreateAssetMenu(menuName = "NPC_SM/Actions/Patrol")]

public class PatrolAction : FSMAction
{

    [SerializeField] Transform[] targets;
    [Tooltip("A list of all targets the NPC should move from")]
    [SerializeField] int curretTarget=0;
    [Tooltip("The current target that the NPC is moving towards")]
    [SerializeField] GameObject NPC;
    [SerializeField] float reachThreshold= .2f;
    [SerializeField] int patrolSpeed=3;

    public override void Execute(NPC_SM stateMachine)
    {

        Debug.Log("IN PATROL ACTION");
       
        if(NPC == null)
        {
            Debug.Log("FOUND NPC");
            NPC = GameObject.Find("SM_NPC");
        }

        if (targets.Length == 0) 
        {
            Debug.Log("FOUND PATOLPOINTS");

            targets = NPC.GetComponentsInChildren<Transform>(false);

        }


        Transform targetWaypoint = targets[curretTarget];

        NPC.transform.position = Vector3.MoveTowards(
           NPC.transform.position,
           targetWaypoint.position,
           patrolSpeed * Time.deltaTime
         );

        if (Vector3.Distance(NPC.transform.position, targetWaypoint.position) <= reachThreshold)
        {
            curretTarget = (curretTarget + 1) % targets.Length;
        }
    }
}
