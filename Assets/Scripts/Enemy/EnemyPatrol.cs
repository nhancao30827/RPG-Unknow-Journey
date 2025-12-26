using UnityEngine;
using UnityEngine.AI;

namespace RPGCore
{
    public class EnemyPatrol : MonoBehaviour
    {
        [Header("Patrol Settings")]
        [SerializeField] private Transform[] patrolPoints;
        [SerializeField] private float waitTimeAtPoint = 2f;
        [SerializeField] private float arriveThreshold = 0.5f;

        private NavMeshAgent agent;
        private int currentPointIndex = 0;
        private float waitTimer = 0f;
        private bool isWaiting = false;

        private void Start()
        {
            agent = GetComponent<NavMeshAgent>();

            if (patrolPoints.Length == 0)
            {
                Debug.LogWarning("No patrol points assigned to EnemyPatrol.");
                enabled = false;
                return;
            }

            GoToNextPoint();
        }

        private void Update()
        {
            if (agent.pathPending || patrolPoints.Length == 0) return;

            // Nếu đã đến điểm
            if (!isWaiting && agent.remainingDistance <= arriveThreshold)
            {
                isWaiting = true;
                waitTimer = 0f;
            }

            // Đợi một chút rồi chuyển điểm
            if (isWaiting)
            {
                waitTimer += Time.deltaTime;
                if (waitTimer >= waitTimeAtPoint)
                {
                    GoToNextPoint();
                    isWaiting = false;
                }
            }
        }

        private void GoToNextPoint()
        {
            if (patrolPoints.Length == 0) return;

            agent.SetDestination(patrolPoints[currentPointIndex].position);

            currentPointIndex = (currentPointIndex + 1) % patrolPoints.Length;
        }
    }
}
