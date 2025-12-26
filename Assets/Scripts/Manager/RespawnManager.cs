using UnityEngine;

namespace RPGCore
{
    public class RespawnManager : MonoBehaviour
    {
        [SerializeField] private GameObject player;


        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.M))
            {
                Debug.Log("Respawning player...");
                RespawnPlayer();
            }
        }

        private void RespawnPlayer()
        {
            if (player != null)
            {
                player.transform.position = this.transform.position; // Respawn at the manager's position
                player.GetComponent<Health>().RecoverFull(); // Reset player's health if Health component exists
                player.GetComponent<Stamina>().RecoverFull(); // Reset player's stamina if Stamina component exists
            }
            else
            {
                Debug.LogWarning("Player GameObject is not assigned in RespawnManager.");
            }
        }
    }
}
