using System;
using System.Collections.Generic;
using System.Linq;
using StarterAssets;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInventory : MonoBehaviour
{
    
    [SerializeField] List<GameObject> weaponDictionary;

    [SerializeField] TextMeshProUGUI ammoText;
    List<WeaponSO> weapons = new List<WeaponSO>();
    
    int currentActiveWeaponIndex = 0;
    GameObject currentActiveWeapon;

    void OnChangeWeapon(InputValue value)
    {
        int previousActiveWeaponIndex = currentActiveWeaponIndex;
        float scrollDelta = value.Get<Vector2>().y;

        if(scrollDelta > 0)
        {
            currentActiveWeaponIndex++;
            Debug.Log("Scroll up");

        } else if (scrollDelta < 0)
        {
            currentActiveWeaponIndex--;
            Debug.Log("Scroll down");
        } else
        {
            Debug.Log("Not Scrolled");
            return;
        }
        
        if(currentActiveWeaponIndex < 0)
        {
            currentActiveWeaponIndex = 0;
            return;
        } else if(currentActiveWeaponIndex >= weapons.Count && weapons.Count > 0)
        {
            currentActiveWeaponIndex = weapons.Count - 1;
            if(currentActiveWeaponIndex != 0) return;
        } else if(currentActiveWeaponIndex >= weapons.Count && weapons.Count == 0)
        {
            currentActiveWeaponIndex = 0;
            return;
        }
        
        SetActiveWeapon(); 
        
    }

    void SetActiveWeapon()
    {
        Debug.Log("Weapons Count: " + weapons.Count);
        if(weapons.Count > 0)  {
            Destroy(currentActiveWeapon);
            currentActiveWeapon = Instantiate(weapons[currentActiveWeaponIndex].weaponPrefab, transform.position, transform.rotation, transform);
            SetAmmoText();
        }
    }


    public void SetAmmoText()
    {
        WeaponSO currentWeapon = weapons[currentActiveWeaponIndex];
        ammoText.text = $"{currentWeapon.CurrentAmmoInMagazine}/{currentWeapon.TotalAmmo}";
    }

    public bool AddWeapon(WeaponSO weaponSO)
    {
        if(!weapons.Any(w => weaponSO.weaponType == w.weaponType))
        {
            weaponSO.CurrentAmmoInMagazine = weaponSO.MaxAmmoInMagazine;
            weaponSO.TotalAmmo = weaponSO.MaxAmmoInMagazine;
            weapons.Add(weaponSO);
            return true;
        } else
        {
            return false;
        }
    }

    public List<WeaponSO> GetWeapons()
    {
        return weapons;
    }

}
