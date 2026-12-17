using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(EnemyAgentContext), typeof(ContextSensor), typeof(PathfindingAgent))]
public class EnemyStateController : MonoBehaviour
{
    public EnemyAgentContext Context { get; private set; }
    public ContextSensor PerceptionSensor { get; private set; }
    public PathfindingAgent PathfindingAgent { get; private set; }
    public EnemyBaseState PathfindingState { get; private set; }
    public EnemyBaseState MovingState { get; private set; }
    public EnemyBaseState StatusAffectedState { get; private set; }
    public EnemyBaseState AttackingBaseState { get; private set; }
    public EnemyBaseState CurrentState { get; private set; }

    private void Awake()
    {
        Context = GetComponent<EnemyAgentContext>();
        PerceptionSensor = GetComponent<ContextSensor>();
        PathfindingAgent = GetComponent<PathfindingAgent>();
        PathfindingState = new PathfindingState(this);
        MovingState = new MovingState(this);
        StatusAffectedState = new StatusAffectedState(this);
        AttackingBaseState = new AttackingBaseState(this);
    }
    private void Start()
    {
        TransitionTo(PathfindingState, "Initialize path");
    }
    private void FixedUpdate()
    {
        CurrentState?.FixedUpdate();
        if(Context.health <= 0)
        {
            Destroy(this.gameObject);
        }
    }

    public void TransitionTo(EnemyBaseState next, string reason)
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
        Debug.Log(this.gameObject.name + " Transition to: " + next + " for " + reason);
        CurrentState.Enter();
    }
}