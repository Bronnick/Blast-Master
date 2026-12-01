using UnityEngine;

public class PickupRotation : MonoBehaviour
{
    
    [SerializeField] float rotationSpeed = 1f;
    Transform weaponPickup;

    void Awake()
    {
        weaponPickup = transform.GetChild(0);
    }

    // Update is called once per frame
    void Update()
    {
        weaponPickup.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
    }
}
