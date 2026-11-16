using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class CannonMachineAI : MonoBehaviour
{
    [Header("Detection")]
    public float detectionRadius = 15f;
    public float attackRange = 2f;

    [Header("Attack")]
    public float attackDamage = 10f;
    public float attackCooldown = 1.5f;

    [Header("Patrol")]
    public Transform waypointA;
    public Transform waypointB;
    public float patrolSpeed = 3f;

    [Header("Chase")]
    public float chaseSpeed = 6f;

    [Header("Escape Gate")]
    public Transform escapeGate;
    public float escapeGateRadius = 3f;
    public float reDetectionBuffer = 20f;

    private NavMeshAgent agent;
    private Transform player;
    private RobotSphereHealth playerHealth;

    private enum State { Patrolling, Chasing, Attacking }
    private State currentState = State.Patrolling;

    private int currentWaypoint = 0;
    private float attackTimer = 0f;
    private Vector3 waypointAPos;
    private Vector3 waypointBPos;
    private bool playerEscaped = false;
    private InstructionUI instructionUI;
    private static bool challengeShown = false;

    void Start()
    {
        challengeShown = false;
        instructionUI = FindAnyObjectByType<InstructionUI>();
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindWithTag("Player").transform;
        playerHealth = player.GetComponent<RobotSphereHealth>();
        waypointAPos = waypointA.position;
        waypointBPos = waypointB.position;
        GoToWaypoint(0);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        float distToPlayer = Vector3.Distance(transform.position, player.position);

        if (playerEscaped)
        {
            if (escapeGate != null)
            {
                float distFromGate = Vector3.Distance(
                    player.position, escapeGate.position);

                if (distFromGate > reDetectionBuffer)
                {
                    playerEscaped = false;
                    Debug.Log("CannonMachine can detect player again.");
                }
            }

            UpdatePatrol(distToPlayer, ignoreDetection: true);
            return;
        }

        switch (currentState)
        {
            case State.Patrolling: UpdatePatrol(distToPlayer, ignoreDetection: false); break;
            case State.Chasing: UpdateChase(distToPlayer); break;
            case State.Attacking: UpdateAttack(distToPlayer); break;
        }
    }

    void UpdatePatrol(float distToPlayer, bool ignoreDetection)
    {
        agent.speed = patrolSpeed;
        agent.updateRotation = true;

        if (!ignoreDetection && distToPlayer <= detectionRadius)
        {
            currentState = State.Chasing;
            return;
        }

        if (agent.isOnNavMesh && agent.isActiveAndEnabled)
        {
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            {
                currentWaypoint = (currentWaypoint == 0) ? 1 : 0;
                GoToWaypoint(currentWaypoint);
            }
        }
    }

    void UpdateChase(float distToPlayer)
    {
        agent.speed = chaseSpeed;
        agent.updateRotation = true;

        if (!challengeShown && instructionUI != null)
        {
            challengeShown = true;
            instructionUI.ShowInstruction(
                "CHALLENGE 3: ESCAPE THE CANNON MACHINE\n\n" +
                "You have been spotted!\n" +
                "Collect glow speed boosts to stay ahead.\n" +
                "Reach the exit door before it catches you!\n\n" 
            );
        }

        if (distToPlayer > detectionRadius)
        {
            currentState = State.Patrolling;
            GoToWaypoint(currentWaypoint);
            return;
        }

        if (distToPlayer <= attackRange)
        {
            agent.ResetPath();
            currentState = State.Attacking;
            return;
        }

        agent.SetDestination(player.position);
    }

    void UpdateAttack(float distToPlayer)
    {
        agent.updateRotation = false;
        Vector3 dir = (player.position - transform.position).normalized;
        dir.y = 0;
        if (dir != Vector3.zero)
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(dir), Time.deltaTime * 10f);

        attackTimer -= Time.unscaledDeltaTime;

        if (attackTimer <= 0f)
        {
            attackTimer = attackCooldown;
            playerHealth?.TakeDamage(attackDamage);
            Debug.Log("CannonMachine attacks! Dealing " + attackDamage + " damage.");
        }

        if (distToPlayer > attackRange)
        {
            agent.updateRotation = true;
            currentState = State.Chasing;
        }

        if (distToPlayer > detectionRadius)
        {
            agent.updateRotation = true;
            currentState = State.Patrolling;
            GoToWaypoint(currentWaypoint);
        }
    }

    void GoToWaypoint(int index)
    {
        if (!agent.isOnNavMesh || !agent.isActiveAndEnabled) return;
        Vector3 target = (index == 0) ? waypointAPos : waypointBPos;
        agent.SetDestination(target);
    }

    public void ForceReturnToPatrol()
    {
        currentState = State.Patrolling;
        playerEscaped = true;
        agent.updateRotation = true;
        GoToWaypoint(currentWaypoint);

        if (escapeGate == null)
            StartCoroutine(ResetEscapeAfterDelay(10f));

        Debug.Log("CannonMachine returning to patrol - player escaped!");
    }

    IEnumerator ResetEscapeAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        playerEscaped = false;
        Debug.Log("CannonMachine escape lockout ended.");
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (escapeGate != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(escapeGate.position, escapeGateRadius);

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(escapeGate.position, reDetectionBuffer);
        }
    }
}