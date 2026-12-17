using UnityEngine;

public class TargetingState : TowerBaseState
{
    public TargetingState(TowerStateController a) : base(a) { }

    protected override void OnEnter()
    {
        return;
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
            int highestHealth = 0;

            foreach(Transform candidateEnemy in agent.Context.VisibleEnemies)
            {
                // get the pathfinding context from the enemies it is targeting
                EnemyAgentContext candidateEnemyContext = candidateEnemy.gameObject.GetComponent<EnemyAgentContext>();
                
                if(candidateEnemyContext.health > highestHealth)
                {
                    highestHealth = candidateEnemyContext.health;
                    bestTarget = candidateEnemy;
                }
            }
            agent.Context.TargetEnemy = bestTarget;
            agent.TransitionTo(agent.AttackingState, "Found best target (" + bestTarget.gameObject.name + ")");
        } else if(agent.towerType == TowerStateController.AgentType.Guard)
        {
            Transform bestTarget = null;
            int furthestOnPath = 1000;
            
            foreach(Transform candidateEnemy in agent.Context.VisibleEnemies)
            {
                if(candidateEnemy != null){
                // get the pathfinding context from the enemies it is targeting
                EnemyAgentContext candidateEnemyContext = candidateEnemy.gameObject.GetComponent<EnemyAgentContext>();
                
                if(candidateEnemyContext.CurrentPath.Count - candidateEnemyContext.CurrentPathIndex < furthestOnPath)
                {
                    furthestOnPath = candidateEnemyContext.CurrentPath.Count - candidateEnemyContext.CurrentPathIndex;
                    bestTarget = candidateEnemy;
                }
                // Debug.Log(candidateEnemyContext.CurrentPath.Count + " " + candidateEnemyContext.CurrentPathIndex);
                }
            }
            agent.Context.TargetEnemy = bestTarget;
            agent.TransitionTo(agent.AttackingState, "Found best target (" + bestTarget.gameObject.name + ")");
        }
        
    }
    protected override void OnExit()
    {
        return;
    }
}