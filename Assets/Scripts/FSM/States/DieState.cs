using UnityEngine;

public class DieState : NinjaState
{
    private readonly int dieHash = Animator.StringToHash("Die");

    public DieState(NinjaController controller) : base(controller) { }

    public override void Enter()
    {
        controller.anim.CrossFade(dieHash, 0.1f);
        controller.rb.linearVelocity = Vector2.zero;
        controller.rb.bodyType = RigidbodyType2D.Kinematic;

        Collider2D col = controller.GetComponent<Collider2D>();
        if (col != null)
        {
            col.enabled = false;
        }

        controller.enabled = false;
    }

    public override void LogicUpdate()
    {
        
    }

    public override void PhysicsUpdate()
    {
        
    }
}