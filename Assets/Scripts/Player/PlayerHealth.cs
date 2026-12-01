using StarterAssets;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] int initialHealth = 100;
    [SerializeField] int criticalHealthAmount = 20;
    [SerializeField] TextMeshProUGUI healthText;

    [SerializeField] GameObject healthAndAmmoPanel;
    [SerializeField] GameObject gameOverOverlay;

    [SerializeField] CinemachineVirtualCamera deathVirtualCamera;
    [SerializeField] Transform weaponCamera;

    StarterAssetsInputs starterAssetsInputs;

    GameManager gameManager;

    int currentHealth;
    Color defaultHealthTextColor;

    void Start()
    {
        starterAssetsInputs = FindFirstObjectByType<StarterAssetsInputs>();
        currentHealth = initialHealth;
        defaultHealthTextColor = healthText.color;
    }

    
    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        SetHealthText();
        if(currentHealth <= 0)
        {
            currentHealth = 0;
            SelfDestroy();
        } 
    }

    public void SelfDestroy()
    {
        weaponCamera.SetParent(null);
        deathVirtualCamera.Priority = 20;
        gameManager = FindAnyObjectByType<GameManager>(); 
        
        healthAndAmmoPanel.SetActive(false);
        gameOverOverlay.SetActive(true);
        starterAssetsInputs.SetCursorState(false);
        //gameManager.ReloadScene();
        Destroy(gameObject);
    }

    public void SetHealthText()
    {
        healthText.text = currentHealth.ToString();
        if(currentHealth <= criticalHealthAmount)
        {
            healthText.color = Color.red;
        } else
        {
            healthText.color = defaultHealthTextColor;
        }
    }
}
