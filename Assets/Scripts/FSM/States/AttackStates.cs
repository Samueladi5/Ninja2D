using UnityEngine;

public class AttackState : NinjaState
{
    private readonly int attackHash = Animator.StringToHash("Attack");
    private float attackTimer;

    private float attackDuration = 0.4f;

    public AttackState(NinjaController controller) : base(controller) { }

    public override void Enter()
    {
        controller.anim.CrossFade(attackHash, 0.1f);
        controller.rb.linearVelocity = Vector2.zero;

        controller.PerformMeleeAttack();

        attackTimer = attackDuration;
    }

    public override void LogicUpdate()
    {
        attackTimer -= Time.deltaTime;
        if (attackTimer <= 0)
        {
            controller.ChangeState(controller.idleState);
        }
    }
}