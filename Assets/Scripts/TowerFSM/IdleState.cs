using UnityEngine;

public class IdleState : TowerBaseState
{
    public IdleState(TowerStateController a) : base(a) { }

    protected override void OnEnter()
    {
        return;
    }
    protected override void OnUpdate()
    {
        agent.PerceptionSensor.DetectVisibleObjects();
        if(agent.Context.VisibleEnemies != null)
        {
            agent.TransitionTo(agent.TargetingState, "Valid target(s) in range");
        }
    }
    protected override void OnExit()
    {
        return;
    }
}