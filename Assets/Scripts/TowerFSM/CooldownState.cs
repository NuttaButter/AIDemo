using UnityEngine;

public class CooldownState : TowerBaseState
{
    public CooldownState(TowerStateController a) : base(a) { }

    protected override void OnEnter()
    {
        return;
    }
    protected override void OnUpdate()
    {
        if(agent.Context.CooldownTimer > 0)
        {
            agent.Context.CooldownTimer -= Time.fixedDeltaTime;
        } else
        {
            agent.TransitionTo(agent.TargetingState, "Off cooldown");
        }

    }
    protected override void OnExit()
    {
        agent.Context.ClearPerception();
        // refresh for when leaving Cooldown
        agent.PerceptionSensor.DetectVisibleObjects();
    }
}