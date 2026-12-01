using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [Header("Ammo Settings")]
    [SerializeField] private int ammoAmount = 15; 
    [SerializeField] private int hpAmount = 15; 
    [SerializeField] private int spAmount = 20;
    [SerializeField] private AudioClip pickupSound;
    [SerializeField] private ExitDoor targetDoor;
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
        else if (CompareTag("Key"))
        {
            ExitDoor door = targetDoor != null ? targetDoor : FindFirstObjectByType<ExitDoor>();
            if (door != null)
            {
                door.CollectKey();
                pickedUp = true;
            }
            else
            {
                Debug.LogWarning("No ExitDoor found in scene for Key pickup!");
            }
        }

        if (pickedUp)
        {
            if (pickupSound != null)
            {
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            }
            Destroy(gameObject);
        }
    }
}