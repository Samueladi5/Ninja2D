using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator))]
public class EnemyAI : MonoBehaviour
{
    public enum State { Patrol, Chase, Attack }
    public State currentState = State.Patrol;

    [Header("AI Stats")]
    public float patrolSpeed = 2f;
    public float chaseSpeed = 4f;
    public int attackDamage = 1;
    public float attackCooldown = 1.5f;

    [Header("Detection Ranges")]
    public float aggroRange = 6f;
    public float attackRange = 1.2f;

    [Header("Patrol Setup")]
    public Transform[] patrolPoints;
    public float patrolWaitTime = 2f; 

    private int currentPatrolIndex = 0;
    private bool isWaiting = false;   
    private float waitTimer = 0f;     
    private Transform playerTransform;
    private PlayerHealth playerHealth;

    private Rigidbody2D rb;
    private Animator anim;
    private float lastAttackTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
            playerHealth = playerObj.GetComponent<PlayerHealth>();
        }
    }

    private void Update()
    {
        if (playerTransform == null || (playerHealth != null && playerHealth.currentHearts <= 0))
        {
            currentState = State.Patrol;
        }
        else
        {
            CheckStateTransitions();
        }

        ExecuteCurrentState();
    }

    private void CheckStateTransitions()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, playerTransform.position);

        if (distanceToPlayer <= attackRange)
        {
            currentState = State.Attack;
            isWaiting = false; 
        }
        else if (distanceToPlayer <= aggroRange)
        {
            currentState = State.Chase;
            isWaiting = false; 
        }
        else
        {
            currentState = State.Patrol;
        }
    }

    private void ExecuteCurrentState()
    {
        switch (currentState)
        {
            case State.Patrol: PatrolLogic(); break;
            case State.Chase: ChaseLogic(); break;
            case State.Attack: AttackLogic(); break;
        }
    }

    private void PatrolLogic()
    {
        if (patrolPoints == null || patrolPoints.Length == 0) return;

        if (isWaiting)
        {
            anim.SetBool("IsMoving", false);
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

            waitTimer -= Time.deltaTime;
            if (waitTimer <= 0)
            {
                isWaiting = false;
                currentPatrolIndex = (currentPatrolIndex + 1) % patrolPoints.Length;
            }
            return;
        }

        anim.SetBool("IsMoving", true);
        Transform targetPoint = patrolPoints[currentPatrolIndex];
        MoveTowards(targetPoint.position, patrolSpeed);

        float distanceX = Mathf.Abs(transform.position.x - targetPoint.position.x);

        if (distanceX < 0.2f)
        {
            isWaiting = true;
            waitTimer = patrolWaitTime;
        }
    }

    private void ChaseLogic()
    {
        anim.SetBool("IsMoving", true);
        MoveTowards(playerTransform.position, chaseSpeed);
    }

    private void AttackLogic()
    {
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        anim.SetBool("IsMoving", false);

        if (Time.time >= lastAttackTime + attackCooldown)
        {
            anim.SetTrigger("AttackTrigger");
            if (playerHealth != null) playerHealth.TakeDamage(attackDamage);
            lastAttackTime = Time.time;
        }
    }

    private void MoveTowards(Vector2 targetPosition, float speed)
    {
        Vector2 direction = (targetPosition - (Vector2)transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * speed, rb.linearVelocity.y);

        if (direction.x > 0)
            transform.localScale = new Vector3(0.45f, 0.45f, 0.45f);
        else if (direction.x < 0)
            transform.localScale = new Vector3(-0.45f, 0.45f, 0.45f);
    }

    #region Gizmoz
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, aggroRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
    #endregion
}