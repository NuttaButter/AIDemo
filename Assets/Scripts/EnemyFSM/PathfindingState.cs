using UnityEngine;

public class PathfindingState : EnemyBaseState
{
    public PathfindingState(EnemyStateController a) : base(a) { }

    protected override void OnEnter()
    {
        agent.PathfindingAgent.RequestPath();
    }
    protected override void OnUpdate()
    {
        agent.TransitionTo(agent.MovingState, "Valid path");
    }
    protected override void OnExit()
    {
        return;
    }
}