using UnityEngine;

public class JumpState : NinjaState
{
    private readonly int jumpHash = Animator.StringToHash("Jump");

    public JumpState(NinjaController controller) : base(controller) { }

    public override void Enter()
    {
        controller.anim.CrossFade(jumpHash, 0.1f);
        controller.rb.linearVelocity = new Vector2(controller.rb.linearVelocity.x, controller.JumpForce);
    }

    public override void LogicUpdate()
    {
        if (controller.isGrounded && controller.rb.linearVelocity.y <= 0)
        {
            if (Mathf.Abs(controller.moveInput) > 0.1f)
                controller.ChangeState(controller.runState);
            else
                controller.ChangeState(controller.idleState);
        }
    }

    public override void PhysicsUpdate()
    {
        controller.rb.linearVelocity = new Vector2(controller.moveInput * controller.MoveSpeed, controller.rb.linearVelocity.y);
    }
}