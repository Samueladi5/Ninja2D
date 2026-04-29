using UnityEngine;

public abstract class NinjaState
{
    protected NinjaController controller;

    public NinjaState(NinjaController controller)
    {
        this.controller = controller;
    }

    public virtual void Enter() { }
    public virtual void HandleInput() { }
    public virtual void LogicUpdate() { }
    public virtual void PhysicsUpdate() { }
    public virtual void Exit() { }
}