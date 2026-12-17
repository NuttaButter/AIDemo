using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed = 10f;
    [SerializeField] private int damage;
    private Transform target;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void FixedUpdate()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, target.position, speed * Time.fixedDeltaTime);

        // for when the projectile reaches very close, do stuff
        if (Vector3.Distance(transform.position, target.position) < 0.05f)
        {
            OnHitTarget();
        }
    }

    private void OnHitTarget()
    {
        EnemyAgentContext enemyContext = target.gameObject.GetComponent<EnemyAgentContext>();
        // checking for sniper projectiles which have high damage
        if(damage >= 20)
        {
            enemyContext.statusAffectTimer = 1.5f;
        }
        enemyContext.health -= damage;
        Destroy(gameObject);
    }
}