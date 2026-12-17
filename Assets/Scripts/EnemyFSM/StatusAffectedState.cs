using UnityEngine;

public class StatusAffectedState : EnemyBaseState
{
    public StatusAffectedState(EnemyStateController a) : base(a) { }

    protected override void OnEnter()
    {
        return;
    }
    protected override void OnUpdate()
    {
        if (agent.Context.statusAffectTimer > 0)
        {
            agent.Context.statusAffectTimer -= Time.fixedDeltaTime;
            return;
        }
        else
        {
            if (agent.Context.CurrentPathIndex >= agent.Context.CurrentPath.Count)
            {
                agent.TransitionTo(agent.AttackingBaseState, "No longer stunned, already at goal");
                return;
            }

            agent.TransitionTo(agent.MovingState, "No longer stunned");
        }
    }
    protected override void OnExit()
    {
        return;
    }
}