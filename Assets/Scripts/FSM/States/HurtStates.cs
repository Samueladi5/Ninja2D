using UnityEngine;

public class HurtState : NinjaState
{
    private readonly int hurtHash = Animator.StringToHash("Hurt");
    private float hurtDuration = 0.4f;
    private float timer;

    public HurtState(NinjaController controller) : base(controller) { }

    public override void Enter()
    {
        controller.anim.CrossFade(hurtHash, 0.1f);
        controller.rb.linearVelocity = Vector2.zero;

        timer = hurtDuration;
    }

    public override void LogicUpdate()
    {
        timer -= Time.deltaTime;

        if (timer <= 0)
        {
            if (Mathf.Abs(controller.moveInput) > 0.1f)
            {
                controller.ChangeState(controller.runState);
            }
            else
            {
                controller.ChangeState(controller.idleState);
            }
        }
    }
}