using UnityEngine;

public class TargetingState : TowerBaseState
{
    public TargetingState(TowerStateController a) : base(a) { }

    protected override void OnEnter()
    {
        // refresh for when leaving Cooldown
        agent.PerceptionSensor.DetectVisibleObjects();
    }
    protected override void OnUpdate()
    {
        if(agent.Context.VisibleEnemies.Count == 0)
        {
            agent.TransitionTo(agent.IdleState, "No more enemies in range");    
            return;
        }

        // AoE tower: algorithm to choose enemy with most enemies nearby
        if(agent.towerType == TowerStateController.AgentType.AoE)
        {
            Transform bestTarget = null;
            int mostEnemiesInRadius = -1;
            // first loop is to check each enemy
            foreach(Transform candidateEnemy in agent.Context.VisibleEnemies)
            {
                int nearbyEnemyCount = 0;
                // second loop is to check each enemy, compared to this one
                foreach(Transform otherEnemy in agent.Context.VisibleEnemies)
                {
                    if(candidateEnemy == otherEnemy)
                    {
                        continue;
                    }

                    float distance = Vector3.Distance(candidateEnemy.position, otherEnemy.position);
                        
                    if(distance <= agent.AoERadius)
                    {
                        nearbyEnemyCount ++;
                    }
                }

                if(nearbyEnemyCount > mostEnemiesInRadius)
                {
                    mostEnemiesInRadius = nearbyEnemyCount;
                    bestTarget = candidateEnemy;
                }
            }
            agent.Context.TargetEnemy = bestTarget;
            // Debug.Log(bestTarget.gameObject.name);
            agent.TransitionTo(agent.AttackingState, "Found best target (" + bestTarget.gameObject.name + ")");
        } else if(agent.towerType == TowerStateController.AgentType.Sniper)
        {
            Transform bestTarget = null;
            agent.TransitionTo(agent.AttackingState, "Found best target (" + bestTarget.gameObject.name + ")");
        } else if(agent.towerType == TowerStateController.AgentType.Guard)
        {
            Transform bestTarget = null;
            agent.TransitionTo(agent.AttackingState, "Found best target (" + bestTarget.gameObject.name + ")");
        }
        
    }
    protected override void OnExit()
    {
        return;
    }
}