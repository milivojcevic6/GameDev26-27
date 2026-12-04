using UnityEngine;
using UnityEngine.AI;

// =====================================================================
//  EnemyAI  (rubric M1, M2, M3, B1)
// ---------------------------------------------------------------------
//  A tiny state machine with three states:
//
//      PATROL --sees you--> CHASE --loses you--> SEARCH --gives up--> PATROL
//                             ^                     |
//                             +------sees you-------+
//
//  M1: NavMeshAgent walks the patrol route and chases the player.
//  M2: the Animator's Speed comes from agent.velocity.
//  M3: every number that makes enemies DIFFERENT lives in EnemyData.
//  B1: Search is the third state - go to where you last saw the player,
//      look around for a while, then go back to patrolling.
//
//  How do you SEE the state while playing? Two ways, no UI needed:
//    - the eye light changes colour (pale white = patrol, red = chase,
//      yellow = search), and
//    - the "State" field in the Inspector updates live.
// =====================================================================
[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public enum State { Patrol, Chase, Search }

    [SerializeField] private EnemyData data;              // <- the variant!
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private Transform player;
    [SerializeField] private Animator animator;
    [SerializeField] private float catchDistance = 1.1f;
    [SerializeField] private float hearingRange = 2.5f;   // too close = noticed even from behind
    [SerializeField] private float waitAtPoint = 1.5f;

    [Header("Eye light colour per state")]
    [SerializeField] private Color patrolEyes = new Color(0.75f, 0.85f, 1f);
    [SerializeField] private Color chaseEyes = Color.red;
    [SerializeField] private Color searchEyes = Color.yellow;

    [Header("Debug - watch this in the Inspector while playing")]
    [SerializeField] private State state = State.Patrol;

    public State CurrentState => state;
    public EnemyData Data => data;

    private NavMeshAgent agent;
    private int nextPoint;
    private float waitTimer;
    private float searchTimer;
    private Vector3 lastSeen;
    private Vector3 startPosition;
    private Light eyes;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        startPosition = transform.position;
        eyes = GetComponentInChildren<Light>();   // the "Eye Glow" light in the prefab
    }

    private void Start()
    {
        // Everything that makes a Stalker different from a Runner comes from the asset.
        agent.speed = data.patrolSpeed;
        foreach (var r in GetComponentsInChildren<SkinnedMeshRenderer>())
            r.sharedMaterial = data.bodyMaterial;

        GoToNextPoint();
    }

    private void Update()
    {
        bool sees = CanSeePlayer();

        switch (state)
        {
            case State.Patrol:
                if (sees) { EnterChase(); break; }
                Patrol();
                break;

            case State.Chase:
                agent.SetDestination(player.position);
                lastSeen = player.position;
                if (Vector3.Distance(transform.position, player.position) < catchDistance) { CatchPlayer(); break; }
                if (!sees) EnterSearch();
                break;

            case State.Search:
                if (sees) { EnterChase(); break; }
                // Walk to the last known position, then turn on the spot "looking around".
                if (!agent.pathPending && agent.remainingDistance < 0.3f)
                    transform.Rotate(0f, 90f * Time.deltaTime, 0f);
                searchTimer -= Time.deltaTime;
                if (searchTimer <= 0f) EnterPatrol();
                break;
        }

        // M2: the agent decides how fast we move, the blend tree just follows.
        animator.SetFloat(SpeedHash, agent.velocity.magnitude, 0.1f, Time.deltaTime);

        // The state, shown in the world instead of on a HUD.
        if (eyes != null)
        {
            eyes.color = state == State.Chase ? chaseEyes : state == State.Search ? searchEyes : patrolEyes;
            eyes.intensity = state == State.Chase ? 3f : 1.5f;
        }
    }

    // ------------------------------------------------------------------ states

    private void EnterChase()
    {
        if (state != State.Chase) Debug.Log(data.displayName + " spotted you!");
        state = State.Chase;
        agent.speed = data.chaseSpeed;   // faster -> agent.velocity grows -> Run animation
    }

    private void EnterSearch()
    {
        state = State.Search;
        agent.speed = data.patrolSpeed;
        agent.SetDestination(lastSeen);
        searchTimer = data.searchTime;
    }

    private void EnterPatrol()
    {
        state = State.Patrol;
        agent.speed = data.patrolSpeed;
        GoToNextPoint();
    }

    // Listener for the key's event (S1): the alarm goes off, and the enemy
    // comes to look where the player is right now. It still has to SEE
    // the player before it starts chasing.
    public void HearAlarm()
    {
        if (!isActiveAndEnabled) return;   // a switched-off enemy hears nothing
        lastSeen = player.position;
        EnterSearch();
        Debug.Log(data.displayName + " heard the alarm and is coming to look.");
    }

    private void Patrol()
    {
        if (agent.pathPending || agent.remainingDistance > 0.3f) return;

        // Arrived: stand still for a moment (shows the Idle animation), then move on.
        waitTimer += Time.deltaTime;
        if (waitTimer >= waitAtPoint) GoToNextPoint();
    }

    private void GoToNextPoint()
    {
        waitTimer = 0f;
        if (patrolPoints.Length == 0) return;
        agent.SetDestination(patrolPoints[nextPoint].position);
        nextPoint = (nextPoint + 1) % patrolPoints.Length;
    }

    // ------------------------------------------------------------------ senses

    private bool CanSeePlayer()
    {
        Vector3 eye = transform.position + Vector3.up * 1.6f;
        Vector3 target = player.position + Vector3.up * 1.2f;
        Vector3 toPlayer = target - eye;
        float distance = toPlayer.magnitude;

        if (distance < hearingRange) return true;                     // right behind us
        if (distance > data.sightRange) return false;                 // too far
        if (Vector3.Angle(transform.forward, toPlayer) > data.fieldOfView * 0.5f) return false;  // outside the cone

        // Is there a wall in between? Triggers (checkpoints, pickups) don't block sight.
        if (Physics.Raycast(eye, toPlayer.normalized, out RaycastHit hit, distance, ~0, QueryTriggerInteraction.Ignore))
            return hit.transform == player || hit.transform.IsChildOf(player);
        return true;
    }

    private void CatchPlayer()
    {
        player.GetComponent<PlayerController>().Respawn();   // back to the last checkpoint (S2)
        Debug.Log("Caught by the " + data.displayName + "! Back to the last checkpoint.");

        agent.Warp(startPosition);   // Warp, not transform.position, for agents
        EnterPatrol();
    }

    // ------------------------------------------------------------------ debug

    private void OnDrawGizmosSelected()
    {
        if (data == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, data.sightRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, hearingRange);
    }
}
