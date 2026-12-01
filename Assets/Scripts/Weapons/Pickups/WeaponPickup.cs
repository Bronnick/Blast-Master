using UnityEngine;

public class WeaponPickup : MonoBehaviour
{
    [SerializeField] WeaponSO weaponSO;
    PlayerInventory playerInventory;

    void Start()
    {
        playerInventory = FindAnyObjectByType<PlayerInventory>();
    }

    
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other) {
        if(other.CompareTag("Player")) {
            ProcessPickup();
            Debug.Log("Pickup");
        }
    }
    

    void ProcessPickup()
    {
        if(playerInventory.AddWeapon(weaponSO))
        {
            Destroy(gameObject);
        }
    }
}
