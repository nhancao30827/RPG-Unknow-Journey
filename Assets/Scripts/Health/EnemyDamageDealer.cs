using UnityEngine;

namespace RPGCore
{
    using System.Collections.Generic;
    using UnityEngine;

    namespace RPGCore
    {
        public class EnemyDamageDealer : MonoBehaviour
        {
            private bool canDealDamage;
            bool hasDealtDamage;

            [SerializeField] float weaponLength;
            [SerializeField] float weaponDamage;
            [SerializeField] private EnemyStatsSO enemyStats;

            private void Awake()
            {
                Debug.Log(enemyStats.attackDamage);
            }

            void Start()
            {
                canDealDamage = false;
                hasDealtDamage = false;

            }

            void Update()
            {
                if (canDealDamage && !hasDealtDamage)
                {
                    RaycastHit hit;
                    int layerMask = 1 << 7;

                    if (Physics.Raycast(transform.position, -transform.up, out hit, weaponLength, layerMask))
                    {
                        if (hit.transform.TryGetComponent(out Health health))
                        {
                            health.TakeDamage(enemyStats.attackDamage);
                            hasDealtDamage = true;

                            Debug.Log($"<color=yellow>[DamageDealer]</color> Hit: {hit.transform.name} Damage: {enemyStats.attackDamage}");
                        }
                    }
                }
            }


            public void StartDealDamage()
            {
                canDealDamage = true;
              

                hasDealtDamage = false;
            }


            public void EndDealDamage()
            {
                canDealDamage = false;
            }

            //private void UpadateDamage()
            //{
            //    weaponDamage = playerRuntimeStats.attack;
            //}

            private void OnDrawGizmos()
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(transform.position, transform.position - transform.up * weaponLength);
            }
        }
    }

}
