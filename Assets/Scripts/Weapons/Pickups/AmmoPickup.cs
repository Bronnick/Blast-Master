using System.Linq;
using UnityEngine;

public class AmmoPickup : MonoBehaviour
{
    [SerializeField] int pistolAmmoToGive = 10;
    [SerializeField] int machineGunAmmoToGive = 100;
    [SerializeField] int sniperRifleAmmoToGive = 5;

    [SerializeField] [Range(0,100)] float pistolAmmoProbability = 30f;
    [SerializeField] [Range(0,100)] float machineGunAmmoProbability = 50f;
    [SerializeField] [Range(0,100)] float sniperRifleAmmoProbability = 20f;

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
        }
    }
    

    void ProcessPickup()
    {
        float initialProb = 100f;
        initialProb -= (Random.Range(0, pistolAmmoProbability) + Random.Range(0, machineGunAmmoProbability) + Random.Range(0, sniperRifleAmmoProbability));

        if(playerInventory.GetWeapons().Any(w => w.weaponType == WeaponType.Pistol) && initialProb >= 0 && initialProb < 30)
        {
            GiveAmmo(WeaponType.Pistol, pistolAmmoToGive, "Pistol");
            return;
        } else if (playerInventory.GetWeapons().Any(w => w.weaponType == WeaponType.MachineGun) && initialProb >= 30 && initialProb < 80)
        {   
            GiveAmmo(WeaponType.MachineGun, machineGunAmmoToGive, "Machine Gun");
            return;
        } else if (playerInventory.GetWeapons().Any(w => w.weaponType == WeaponType.SniperRifle) && initialProb >= 80 && initialProb < 100)
        {
            GiveAmmo(WeaponType.SniperRifle, sniperRifleAmmoToGive, "Sniper Rifle");
            return;
        }

        if(playerInventory.GetWeapons().Any(w => w.weaponType == WeaponType.Pistol))
        {
            GiveAmmo(WeaponType.Pistol, pistolAmmoToGive, "Pistol");
            return;
        }
    }

    void GiveAmmo (WeaponType weaponType, int ammoToGive, string gunName)
    {
        WeaponSO weaponSO = playerInventory.GetWeapons().First(w => w.weaponType == weaponType);
        weaponSO.TotalAmmo += ammoToGive;
        playerInventory.SetAmmoText();
        Destroy(gameObject);
        return;
    }
}
