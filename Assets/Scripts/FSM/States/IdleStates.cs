using UnityEngine;

public class IdleState : NinjaState
{
    private readonly int idleHash = Animator.StringToHash("Idle");

    public IdleState(NinjaController controller) : base(controller) { }

    public override void Enter()
    {
        controller.anim.CrossFade(idleHash, 0.1f);
        controller.rb.linearVelocity = new Vector2(0, controller.rb.linearVelocity.y);
    }

    public override void LogicUpdate()
    {
        if (Mathf.Abs(controller.moveInput) > 0.1f)
            controller.ChangeState(controller.runState);

        if (controller.jumpInput && controller.isGrounded)
            controller.ChangeState(controller.jumpState);

        if (controller.attackInput)
            controller.ChangeState(controller.attackState);

        if (controller.throwInput)
            controller.ChangeState(controller.throwState);
    }
}