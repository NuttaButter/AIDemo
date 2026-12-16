using UnityEditorInternal;
using UnityEngine;

public class AttackingState : TowerBaseState
{
    public AttackingState(TowerStateController a) : base(a) { }

    protected override void OnEnter()
    {
        return;
    }
    protected override void OnUpdate()
    {
        agent.PerceptionSensor.Fire(agent.Context.TargetEnemy);
        if(agent.towerType == TowerStateController.AgentType.AoE)
        {
            agent.Context.CooldownTimer = 2.5f;
        }
        if(agent.towerType == TowerStateController.AgentType.Sniper)
        {
            agent.Context.CooldownTimer = 4.5f;
        }
        if(agent.towerType == TowerStateController.AgentType.Guard)
        {
            agent.Context.CooldownTimer = 0.8f;
        }
        agent.TransitionTo(agent.CooldownState, "Reloading");
    }
    protected override void OnExit()
    {
        return;
    }
}