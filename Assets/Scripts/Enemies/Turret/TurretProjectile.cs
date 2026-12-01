using UnityEngine;

public class TurretProjectile : MonoBehaviour
{
    [SerializeField] int playerDamage = 20;
    ParticleSystem destroyParticles;
    Rigidbody rb;

    void Awake()
    {
        destroyParticles = GetComponentInChildren<ParticleSystem>();
        rb = GetComponent<Rigidbody>();
    }

    void Start()
    {
        //rb.linearVelocity
    }

    void OnCollisionEnter(Collision collision)
    {
        HandleParticles();
        HandlePlayerHit(collision);
        Destroy(gameObject);
    }

    void HandleParticles()
    {
        destroyParticles.Play();
        destroyParticles.transform.SetParent(null);
    }

    void HandlePlayerHit(Collision collision)
    {
        PlayerHealth playerHealth;
        if(collision.gameObject.TryGetComponent<PlayerHealth>(out playerHealth))
        {
            Debug.Log("PLAYER HIT!");
            playerHealth.TakeDamage(playerDamage);
        }
    }
}
