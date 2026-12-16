using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Stores the Tower's current perceived objects.
/// </summary>
public sealed class TowerAgentContext : MonoBehaviour
{
    public List<Transform> VisibleEnemies { get; set; } = new List<Transform>();
    public Transform TargetEnemy { get; set; }
    public float CooldownTimer { get; set; }

    /// <summary>
    /// Clears object perception values before the next perception update.
    /// </summary>
    public void ClearPerception()
    {
        VisibleEnemies.Clear();
        TargetEnemy = null;
    }
}

