using System.Collections.Generic;
using UnityEngine;

namespace RPGCore
{
    public class DamageDealer : MonoBehaviour
    {
        bool canDealDamage;
        List<GameObject> hasDealtDamage;

        [SerializeField] float weaponLength;
        [SerializeField] float weaponDamage;
        [SerializeField] private PlayerRuntimeStats playerRuntimeStats; 

        private void Awake()
        {
            playerRuntimeStats = GameObject.FindFirstObjectByType<PlayerRuntimeStats>();
        }

        void Start()
        {
            canDealDamage = false;
            hasDealtDamage = new List<GameObject>();
            
        }

        void Update()
        {
            if (canDealDamage)
            {
                RaycastHit hit;

                int layerMask = 1 << 10;
                if (Physics.Raycast(transform.position, -transform.up, out hit, weaponLength, layerMask))
                {
                    //if (hit.transform.TryGetComponent(out EnemyController enemy) && !hasDealtDamage.Contains(hit.transform.gameObject))
                    //{
                        //enemy.TakeDamage(weaponDamage);
                        //enemy.HitVFX(hit.point);
                        if (!hasDealtDamage.Contains(hit.transform.gameObject))
                        {
                        hasDealtDamage.Add(hit.transform.gameObject);

                        Debug.Log(
                            $"<color=yellow>[DamageDealer]</color> " +
                            $"<color=cyan>Hit:</color> <b>{hit.transform.name}</b> " +
                            $"<color=green>Damage:</color> <b>{weaponDamage}</b> " +
                            $"<color=magenta>Point:</color> {hit.point} " +
                            $"<color=orange>Distance:</color> {hit.distance:F2}"
                        );
                    }
                    //}
                }
            }

            //UpadateDamage();
        }

        public void StartDealDamage()
        {
            canDealDamage = true;
            foreach (var obj in hasDealtDamage)
            {
                if (obj != null)
                {
                    obj.GetComponent<EnemyHealth>()?.TakeDamage(playerRuntimeStats.attack);
                }
            }
            hasDealtDamage.Clear();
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
