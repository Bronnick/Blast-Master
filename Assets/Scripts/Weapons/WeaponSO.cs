using UnityEngine;

[CreateAssetMenu(fileName = "WeaponSO", menuName = "Scriptable Objects/WeaponSO")]
public class WeaponSO : ScriptableObject
{
    public GameObject weaponPrefab;
    public WeaponType weaponType = WeaponType.Pistol;

    public int Damage = 34;
    public float FireRate = .5f;
    public bool IsAutomatic = false;

    
    public int MaxAmmoInMagazine = 12;
    public int CurrentAmmoInMagazine = 12;
    
    public int TotalAmmo = 120;
   



    public bool canZoom = false;
}

public enum WeaponType
{
    Pistol,
    MachineGun,
    SniperRifle
}