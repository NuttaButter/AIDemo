using UnityEditorInternal;
using UnityEngine;

public class MovingState : EnemyBaseState
{
    public MovingState(EnemyStateController a) : base(a) { }

    protected override void OnEnter()
    {
        return;
    }
    protected override void OnUpdate()
    {
        if(agent.Context.statusAffectTimer > 0)
        {
            agent.TransitionTo(agent.StatusAffectedState, "Stunned by sniper");
        }
        // Sense before deciding how to move.
        agent.PerceptionSensor.RefreshAvailableDirections();
        // Debug.Log(context.CurrentPath.Count);

        // Stop when no usable path exists.
        if (agent.Context.CurrentPath.Count == 0 || agent.Context.CurrentPathIndex >= agent.Context.CurrentPath.Count)
        {
            return;
        }

        // Advance after reaching the current path node.
        GridNode currentPathNode = agent.Context.CurrentPath[agent.Context.CurrentPathIndex];
        Vector3 directionToNode = currentPathNode.WorldPosition - agent.PathfindingAgent.rigidBody.position;
        directionToNode.y = 0f;
        if (directionToNode.magnitude <= agent.PathfindingAgent.nodeReachDistance)
        {
            agent.Context.CurrentPathIndex++;
            agent.Context.ClearCommittedDirection();
        }

        // Stop after reaching the end of the path.
        if (agent.Context.CurrentPathIndex >= agent.Context.CurrentPath.Count)
        {
            agent.TransitionTo(agent.AttackingBaseState, "Reached goal");
            return;
        }

        // Calculate the desired direction toward the current path node.
        currentPathNode = agent.Context.CurrentPath[agent.Context.CurrentPathIndex];
        Vector3 desiredDirection = currentPathNode.WorldPosition - agent.PathfindingAgent.rigidBody.position;
        desiredDirection.y = 0f;

        // Select the available local direction that best supports the path.
        Vector3 movementDirection = agent.PathfindingAgent.SelectBestAvailableDirection(desiredDirection);
        if (movementDirection.sqrMagnitude <= 0f)
        {
            return;
        }

        // Rotate and move the enemy
        agent.PathfindingAgent.RotateAgent(movementDirection);
        agent.PathfindingAgent.MoveAgent(movementDirection);
    }
    protected override void OnExit()
    {
        return;
    }
}