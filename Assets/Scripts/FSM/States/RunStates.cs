using UnityEngine;

public class RunState : NinjaState
{
    private readonly int runHash = Animator.StringToHash("Run");

    public RunState(NinjaController controller) : base(controller) { }

    public override void Enter()
    {
        controller.anim.CrossFade(runHash, 0.1f);
    }

    public override void LogicUpdate()
    {
        if (Mathf.Abs(controller.moveInput) == 0f)
            controller.ChangeState(controller.idleState);

        if (controller.jumpInput && controller.isGrounded)
            controller.ChangeState(controller.jumpState);

        if (controller.attackInput)
            controller.ChangeState(controller.attackState);

        if (controller.throwInput)
            controller.ChangeState(controller.throwState);
    }

    public override void PhysicsUpdate()
    {
        controller.rb.linearVelocity = new Vector2(controller.moveInput * controller.MoveSpeed, controller.rb.linearVelocity.y);
    }
}