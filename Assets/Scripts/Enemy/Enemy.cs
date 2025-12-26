using UnityEngine;
using UnityEngine.AI;

namespace RPGCore
{
    [RequireComponent(typeof(NavMeshAgent), typeof(Animator))]
    public class Enemy : MonoBehaviour
    {
        [SerializeField] float attackCooldown = 3f;
        [SerializeField] float attackRange = 1f;
        [SerializeField] float aggroRange = 4f;

        private GameObject player;
        private NavMeshAgent navMeshAgent;
        private Animator animator;

        private float timePassed;
        private float newDestinationCoolDown = 0.5f;

        private void Start()
        {
            player = GameObject.FindGameObjectWithTag("Player");
            if (player == null)
            {
                Debug.LogError("Player not found in the scene.");
                return;
            }
            navMeshAgent = GetComponent<NavMeshAgent>();
            animator = GetComponent<Animator>();
        }

         private void Update()
         {
            animator.SetFloat("Speed", navMeshAgent.velocity.magnitude/navMeshAgent.speed);

            if (timePassed >= attackCooldown)
            {
                if (Vector3.Distance(transform.position, player.transform.position) <= attackRange)
                {
                    animator.SetTrigger("Attack");
                    timePassed = 0f; // Reset the cooldown after attacking
                }

            }
            timePassed += Time.deltaTime;

            if (newDestinationCoolDown <= 0 && Vector3.Distance(transform.position, player.transform.position) <= aggroRange)
            {
                navMeshAgent.SetDestination(player.transform.position);
                newDestinationCoolDown = 0.5f; // Reset the cooldown for setting a new destination
            }
            newDestinationCoolDown -= Time.deltaTime;
            transform.LookAt(player.transform.position);
         }

         private void OnDrawGizmos()
         {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, attackRange);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, aggroRange);
        }
    }

    
}
