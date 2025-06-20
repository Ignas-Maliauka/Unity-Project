using UnityEngine;
using UnityEngine.AI;

public class EnemyBlobAi : MonoBehaviour
{
    private float timeLoop = 0;
    private float loopMax = 0.5f;
    private float idleTimer = 0;
    public EnemyStats stats;
    private bool withinRange = false;
    private bool withinAttackRange = false;
    private bool walkingToDestination = false;
    private bool walkPointSet = false;
    private GameObject player;
    private NavMeshAgent agent;
    private Vector3 walkPoint;
    private EnemyStats.states currentState;
    private void Start()
    {
        player = GameObject.Find("Player");
        agent = GetComponent<NavMeshAgent>();
    }
    private void Update()
    {
        timeLoop += Time.deltaTime;
        idleTimer += Time.deltaTime;

        if ((transform.position - player.transform.position).magnitude <= stats.attackRange)
        {
            currentState = EnemyStats.states.attacking;
        }
        if (EnemyStats.states.attacking == currentState)
        {
            if ((transform.position - player.transform.position).magnitude <= stats.attackRange)
            {
                Attack();
            }
            else
            {
                currentState = EnemyStats.states.chasing;
            }
        }
        else
        {
            if (timeLoop >= loopMax)
            {
                CheckState();
                timeLoop = 0;
            }
        }
        

    }
    private void CheckState()
    {
        switch (currentState)
        {
            case EnemyStats.states.idle:
                Idling();
                break;
            case EnemyStats.states.searching:
                if (Physics.CheckSphere(transform.position, stats.sightRange, stats.targetLayers))
                {
                    currentState = EnemyStats.states.chasing;
                }
                else
                {
                    Searching();
                }
                break;
            case EnemyStats.states.chasing:
                if ((transform.position - player.transform.position).magnitude < stats.sightRange * 2)
                {
                    Chasing();
                }
                else
                {
                    currentState = EnemyStats.states.idle;
                }
                break;
            default:
                currentState = EnemyStats.states.idle;
                break;
        }
    }
    private void Searching()
    {
        if (!walkPointSet)
        {
            NewWalkPoint();
        }
        if (walkPointSet)
        {
            agent.SetDestination(walkPoint);
        }
        Vector3 distanceToDestination = transform.position - walkPoint;
        if (distanceToDestination.magnitude < 1f)
        {
            //might need to make it idle here, stop it from moving towards destination more
            currentState = EnemyStats.states.idle;
            walkPointSet = false;
        }
    }
    private void Attack()
    {
        agent.ResetPath();
    }
    private void Chasing()
    {
        agent.SetDestination(player.transform.position);
    }
    private void Idling()
    {
        if (idleTimer >= 3)
        {
            currentState = EnemyStats.states.searching;
            idleTimer = 0;
        }

    }
    private void NewWalkPoint()
    {
        float randomX = UnityEngine.Random.Range(-stats.walkPointRange, stats.walkPointRange);
        float randomZ = UnityEngine.Random.Range(-stats.walkPointRange, stats.walkPointRange);

        walkPoint = new Vector3(randomX + transform.position.x, transform.position.y, transform.position.z + randomZ);

        if (!Physics.Raycast(walkPoint, -transform.up, 2f, stats.walkableLayers))
        {
            walkPoint = Vector3.zero;
        }
        else
        {
            walkPointSet = true;
        }
    }
}
