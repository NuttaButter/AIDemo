using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(TowerAgentContext), typeof(TowerPerceptionSensor))]
public class TowerStateController : MonoBehaviour
{
    public enum AgentType
    {
        AoE,
        Sniper,
        Guard
    }
    [SerializeField] public AgentType towerType;
    [SerializeField] public float AoERadius = 1.5f;
    public TowerAgentContext Context { get; private set; }
    public TowerPerceptionSensor PerceptionSensor { get; private set; }
    public TowerBaseState IdleState { get; private set; }
    public TowerBaseState TargetingState { get; private set; }
    public TowerBaseState AttackingState { get; private set; }
    public TowerBaseState CooldownState { get; private set; }
    public TowerBaseState CurrentState { get; private set; }

    private void Awake()
    {
        Context = GetComponent<TowerAgentContext>();
        PerceptionSensor = GetComponent<TowerPerceptionSensor>();
        IdleState = new IdleState(this);
        TargetingState = new TargetingState(this);
        AttackingState = new AttackingState(this);
        CooldownState = new CooldownState(this);
    }
    private void Start()
    {
        TransitionTo(IdleState, "Default state");
    }
    private void FixedUpdate()
    {
        CurrentState?.FixedUpdate();
    }

    public void TransitionTo(TowerBaseState next, string reason)
    {
        /* TODO: Exit, assign, log, Enter. */
        if (next == null || next == CurrentState)
        {
            return;
        }
        // string PreviousStateName = CurrentState == null ? "None" : CurrentState.Name;
        if (CurrentState != null)
        {
            CurrentState.Exit();
        }
        CurrentState = next;
        // Day26_StateDebug.LogTransition(PreviousStateName, CurrentState.Name, reason);
        Debug.Log("Transition to: " + next + " for " + reason);
        CurrentState.Enter();
    }
}