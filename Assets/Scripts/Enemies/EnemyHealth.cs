using UnityEngine;

public class EnemyHealth : MonoBehaviour
{

    [SerializeField] int initialHealth = 100;
    [SerializeField] ParticleSystem destroyParticles;

    GameManager gameManager;

    int currentHealth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        currentHealth = initialHealth;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        if(currentHealth <= 0)
        {
            SelfDestroy();
        }  
    }

    public void SelfDestroy()
    {
        gameManager.OnEnemyDestroy();
        Instantiate(destroyParticles, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
