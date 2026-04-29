using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator), typeof(Rigidbody2D), typeof(Collider2D))]
public class EnemyHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 3; 
    public int currentHealth { get; private set; }

    public event Action<int, int> OnHealthChanged;

    [Header("Hitstun (Fighting Game Feel)")]
    [SerializeField] private float stunDuration = 0.4f; 

    private Animator anim;
    private EnemyAI ai;
    private Rigidbody2D rb;
    private Collider2D col;

    private void Awake()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        ai = GetComponent<EnemyAI>();
        rb = GetComponent<Rigidbody2D>();
        col = GetComponent<Collider2D>();
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        anim.SetTrigger("HurtTrigger");

        if (currentHealth <= 0)
        {
            Die();
            GameManager.Get().GameWin();
        }
        else
        {
            if (ai != null) StartCoroutine(HitstunRoutine());
        }
    }

    private IEnumerator HitstunRoutine()
    {
        ai.enabled = false;
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);

        yield return new WaitForSeconds(stunDuration);

        ai.enabled = true;
    }

    private void Die()
    {
        anim.SetTrigger("DieTrigger");

        if (ai != null) ai.enabled = false;

        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        col.enabled = false;   
    }
}