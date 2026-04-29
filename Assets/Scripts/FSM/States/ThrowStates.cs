using UnityEngine;

public class ThrowState : NinjaState
{
    private readonly int throwHash = Animator.StringToHash("Throw");
    private float throwTimer = 0.4f;

    public ThrowState(NinjaController controller) : base(controller) { }

    public override void Enter()
    {
        controller.anim.CrossFade(throwHash, 0.1f);
        controller.rb.linearVelocity = Vector2.zero;
        throwTimer = 0.4f;

        controller.SpawnKunai();
    }

    public override void LogicUpdate()
    {
        throwTimer -= Time.deltaTime;
        if (throwTimer <= 0)
        {
            controller.ChangeState(controller.idleState);
        }
    }
}