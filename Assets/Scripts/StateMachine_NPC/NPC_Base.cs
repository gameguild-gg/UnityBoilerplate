using System;
using System.Drawing;
using System.Security.Cryptography.X509Certificates;
using Unity.VisualScripting;
using UnityEngine;
using static Unity.Collections.AllocatorManager;
using static UnityEngine.GraphicsBuffer;

public class NPC_Base : MonoBehaviour
{

    private enum NPC_State { Idle, Follow , Flee, Patrol }

    [SerializeField] NPC_State state = NPC_State.Idle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [Header("Player")]
    [SerializeField] protected Transform player;
    [SerializeField] PlayerStats playerStats;

    [Header("lol")]
    [SerializeField] Transform safezone;
    [SerializeField] float radius;

    [SerializeField] Rigidbody2D rigidbody;

    [Header("Movement Stats")]
    [SerializeField] float fleeSpeed = 3.5f;
    [SerializeField] int followSpeed = 3;
    [SerializeField] int followSeperationDistance=1;
    [SerializeField] int patrolSpeed = 3;
    [SerializeField] int safeDistance = 1;

    [SerializeField] Transform[] targets;
    [SerializeField] int currentTarget;
    public string AnimKey
    {
        get
        {
            switch (state)
            {
                case NPC_State.Follow: return "Follow";
                case NPC_State.Flee: return "Flee";
                case NPC_State.Patrol: return "Patrol";
                default: return "Idle"; 
            }
        }
    }
    // all animation names this enemy uses (for the animator's "fill animation names" menu).
    public  string[] AnimationKeys { get; }


    public event Action<string> OnStateChanged;

    protected  string StateName { get; }

    protected virtual void Awake()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        rigidbody.gravityScale = 0f;
        rigidbody.freezeRotation = true;
        rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    protected void NotifyStateChanged() => OnStateChanged?.Invoke(StateName);

    public bool isPlayerInRange()
    {
        if (player == null) return false;
        return Vector2.Distance(player.position, this.transform.position) <= radius;
    }

    private void Enter(NPC_State next)
    {
        
        state = next;
        
        switch (next)
        {
            case NPC_State.Flee:
                state = NPC_State.Flee;
                break;

            case NPC_State.Follow:
                state = NPC_State.Follow;
                break;

            case NPC_State.Idle:
                state = NPC_State.Idle;
                break;

            case NPC_State.Patrol:
                state = NPC_State.Patrol;
                break;

            default:
                state = next;
                break;
        }
         
        NotifyStateChanged();
       
    }


    public void CheckInRange()
    {
        if(state== NPC_State.Idle)
        {
            return;
        }

        if (Vector2.Distance(safezone.position, this.transform.position) <= radius)
        {
            Debug.Log("Idle");
            state = NPC_State.Idle;
            return;

            //idle
        }

        if ( Vector2.Distance(player.position, this.transform.position) <= radius)
        {
            if (playerStats.StateMeter <= 25)
            {
                Debug.Log("Flee");
                state = NPC_State.Flee;
                return;
                //flee
            }

            if (playerStats.StateMeter >= 75) 
            {
                Debug.Log("Follow");
                state = NPC_State.Follow;
                return;
                //fokkow            
            }
        }

        else
        {
            state= NPC_State.Patrol;
        }
    }

    public void follow()
    {
        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance > followSeperationDistance)
        {
            transform.position = Vector3.MoveTowards(
                transform.position,
                player.transform.position,
                followSpeed * Time.deltaTime
            );
        }

    }


    public void flee()
    {
        float distance = Vector3.Distance(transform.position, player.transform.position);

        if (distance < safeDistance)
        {
            Vector3 direction = transform.position - player.transform.position;
            direction.Normalize();

            transform.position += direction * fleeSpeed * Time.deltaTime;
        }

    }

    public void patrol()
    {
        if (targets.Length == 0) return;

        Transform targetWaypoint = targets[currentTarget];

        // Move towards the current waypoint
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetWaypoint.position,
            patrolSpeed * Time.deltaTime
        );

        // Check if close enough to the waypoint
        if (Vector3.Distance(transform.position, targetWaypoint.position) <= safeDistance)
        {
            currentTarget = (currentTarget + 1) % targets.Length;
        }
    }



    private void Update()
    {
        switch (state)
        {
            case NPC_State.Idle:

                break;

            case NPC_State.Follow:

                follow();
                break;

            case NPC_State.Flee:
                flee();
                break;

            case NPC_State.Patrol:
                patrol();
                break;
            

        }
    }

    private void FixedUpdate()
    {
        CheckInRange();
    }
}
