using UnityEngine;
using UnityEngine.AI;

public class EnemyFollow : MonoBehaviour
{
    [Header("References")]
    public Transform target; // Player

    [Header("Chase Settings")]
    public float chaseRange = 10f;
    public float stopDistance = 2f;

    private NavMeshAgent agent;
    private float distanceToTarget;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        if (target == null) return;

        distanceToTarget = Vector3.Distance(transform.position, target.position);

        if (distanceToTarget <= chaseRange)
        {
            agent.isStopped = false;
            agent.SetDestination(target.position);

            // Nếu gần quá thì đứng lại
            if (distanceToTarget <= stopDistance)
            {
                agent.isStopped = true;
                // Ở đây có thể thêm animation tấn công
            }
        }
        else
        {
            agent.isStopped = true;
        }
    }

    private void OnDrawGizmosSelected()
    {
        // Vẽ vùng truy đuổi
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, chaseRange);
    }
}
