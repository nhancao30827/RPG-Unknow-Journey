using UnityEngine;

namespace RPGCore
{
    public class WeaponHandler : MonoBehaviour
    {
        [SerializeField] private GameObject SwordHand;
        [SerializeField] private GameObject SwordSheath;
        [SerializeField] private GameObject Weapon;

        private GameObject currentWeaponInHand;
        private GameObject currentWeaponInSheath;

        private void Start()
        {
            
            currentWeaponInSheath = Instantiate(Weapon, SwordSheath.transform);
            Debug.Log("Weapon instantiated in sheath: " + currentWeaponInSheath.name);
        }

        public void EquipWeapon()
        {
            currentWeaponInHand = Instantiate(Weapon, SwordHand.transform);
            Destroy(currentWeaponInSheath);
        }

        public void SheathWeapon()
        {
            currentWeaponInSheath = Instantiate(Weapon, SwordSheath.transform);
            Destroy(currentWeaponInHand);
        }

        public void StartDealDamage()
        { 
            currentWeaponInHand.GetComponentInChildren<DamageDealer>().StartDealDamage();
        }    

        public void EndDealDamage()
        {
            currentWeaponInHand.GetComponentInChildren<DamageDealer>().EndDealDamage();
        }
    }
}
