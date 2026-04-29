using UnityEngine;
using UnityEngine.InputSystem; 

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(SpriteRenderer))]
public class NinjaController : MonoBehaviour
{
    [Header("Movement Stats")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpForce = 10f;

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.2f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Jump Physics")]
    [SerializeField] private float fallMultiplier = 2.5f;

    [Header("Combat Setup")]
    [SerializeField] private GameObject kunaiPrefab;
    [SerializeField] private Transform throwPoint;

    [Header("Melee Setup")]
    [SerializeField] private Transform meleePoint;      
    [SerializeField] private float meleeRange = 0.5f;
    [SerializeField] private int meleeDamage = 1;
    [SerializeField] private LayerMask enemyLayer;

    public Rigidbody2D rb { get; private set; }
    public Animator anim { get; private set; }
    public SpriteRenderer spriteRender { get; private set; }

    public NinjaState CurrentState { get; private set; }

    // Init state
    public IdleState idleState { get; private set; }
    public RunState runState { get; private set; }
    public JumpState jumpState { get; private set; }
    public AttackState attackState { get; private set; }
    public ThrowState throwState { get; private set; } 
    public HurtState hurtState { get; private set; }
    public DieState dieState { get; private set; }

    
    //chache input
    public float moveInput { get; private set; }
    public bool jumpInput { get; private set; }
    public bool attackInput { get; private set; }
    public bool throwInput { get; private set; }
    public int facingDir { get; private set; } = 1;
    public bool isGrounded { get; private set; }

    //getter 
    public float MoveSpeed => moveSpeed;
    public float JumpForce => jumpForce;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        spriteRender = GetComponent<SpriteRenderer>();

        idleState = new IdleState(this);
        runState = new RunState(this);
        jumpState = new JumpState(this);
        attackState = new AttackState(this);
        throwState = new ThrowState(this); 
        hurtState = new HurtState(this);
        dieState = new DieState(this);
    }

    private void Start() => ChangeState(idleState);

    private void Update()
    {
        if (GameManager.Get() != null && GameManager.Get().currentState != GameManager.GameState.Playing)
        {
            moveInput = 0; 
            return;        
        }

        CheckGrounded();
        GatherInput();
        CurrentState?.HandleInput();
        CurrentState?.LogicUpdate();
        FlipCharacter();

        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
    }

    private void FixedUpdate()
    {
        CurrentState?.PhysicsUpdate();

        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up * Physics2D.gravity.y * (fallMultiplier - 1) * Time.fixedDeltaTime;
        }
    }

    public void ChangeState(NinjaState newState)
    {
        CurrentState?.Exit();
        CurrentState = newState;
        CurrentState?.Enter();
    }

    private void GatherInput()
    {
        moveInput = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.dKey.isPressed) moveInput += 1f;
            if (Keyboard.current.aKey.isPressed) moveInput -= 1f;

            jumpInput = Keyboard.current.spaceKey.wasPressedThisFrame;
        }

        if (Mouse.current != null)
        {
            attackInput = Mouse.current.leftButton.wasPressedThisFrame;
            throwInput = Mouse.current.rightButton.wasPressedThisFrame;
        }
    }

    private void CheckGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
    }

    private void FlipCharacter()
    {
        if (moveInput > 0 && facingDir == -1)
            Flip();
        else if (moveInput < 0 && facingDir == 1)
            Flip();
    }

    private void Flip()
    {
        facingDir *= -1;
        Vector3 scale = transform.localScale;
        scale.x *= -1; 
        transform.localScale = scale;
    }

    public void TakeDamage() { if (CurrentState != dieState) ChangeState(hurtState); }
    public void Die() { ChangeState(dieState); }
    public void SpawnKunai()
    {
        if (kunaiPrefab == null || throwPoint == null) return;

        GameObject kunai = Instantiate(kunaiPrefab, throwPoint.position, transform.rotation);
        kunai.GetComponent<KunaiProjectile>()?.Setup(facingDir);
    }

    public void PerformMeleeAttack()
    {
        if (meleePoint == null) return;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(meleePoint.position, meleeRange, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
        {
            EnemyHealth health = enemy.GetComponent<EnemyHealth>();
            if (health != null)
            {
                health.TakeDamage(meleeDamage);
            }
        }
    }


    #region Gizmos
    private void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
        }

        if (meleePoint != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(meleePoint.position, meleeRange);
        }
    }
    #endregion
}