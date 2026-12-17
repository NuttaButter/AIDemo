using UnityEngine;

public class AttackingBaseState : EnemyBaseState
{
    public AttackingBaseState(EnemyStateController a) : base(a) { }

    protected override void OnEnter()
    {
        return;
    }
    protected override void OnUpdate()
    {
        // this is where I would add logic for the enemies to damage the base
        // however this was set to be in scope in part 1
        if(agent.Context.statusAffectTimer > 0)
        {
            agent.TransitionTo(agent.StatusAffectedState, "Stunned by sniper");
        }
    }
    protected override void OnExit()
    {
        return;
    }
}