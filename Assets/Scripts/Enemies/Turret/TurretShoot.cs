using UnityEngine;

public class TurretShoot : MonoBehaviour
{
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] Transform projectileSpawnPoint;
    [SerializeField] float fireRate = 1f;
    [SerializeField] float projectileSpeed = 100f;

    TurretRotation turretRotation;

    float timeSinceLastShot = 0f;

    void Start()
    {
        turretRotation = GetComponent<TurretRotation>();
    }

   
    void Update()
    {
        
    }

    void FixedUpdate()
    {
        timeSinceLastShot += Time.fixedDeltaTime;
        if(turretRotation.CanHitPlayer()) Shoot();
    }

    void Shoot()
    {
        if(timeSinceLastShot >= (1f / fireRate))
        {
            GameObject projectile = Instantiate(projectilePrefab, projectileSpawnPoint.position, Quaternion.identity);
            projectile.GetComponent<Rigidbody>().linearVelocity = transform.forward * projectileSpeed * Time.deltaTime;
            timeSinceLastShot = 0;
        }
    }
}
