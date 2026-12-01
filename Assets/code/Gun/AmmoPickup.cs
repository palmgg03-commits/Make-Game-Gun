using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [Header("Ammo Settings")]
    [SerializeField] private int ammoAmount = 15; 
    [SerializeField] private int hpAmount = 15; 
    [SerializeField] private int spAmount = 20; 

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        bool pickedUp = false;

        if (CompareTag("Ammo"))
        {
            GunController gun = other.GetComponentInChildren<GunController>();
            if (gun != null)
            {
                gun.AddAmmo(ammoAmount);
                pickedUp = true;
            }
        }
        else if (CompareTag("Heal"))
        {
            PlayerController player = other.GetComponentInParent<PlayerController>() ?? other.GetComponentInChildren<PlayerController>();
            if (player != null)
            {
                player.AddHP(hpAmount);
                pickedUp = true;
            }
        }
        else if (CompareTag("SP"))
        {
            PlayerController player = other.GetComponentInParent<PlayerController>() ?? other.GetComponentInChildren<PlayerController>();
            if (player != null)
            {
                player.AddSP(spAmount);
                pickedUp = true;
            }
        }

        if (pickedUp)
        {
            Destroy(gameObject);
        }
    }
}