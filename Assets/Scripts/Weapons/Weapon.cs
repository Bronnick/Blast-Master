using StarterAssets;
using Unity.Cinemachine;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Weapon : MonoBehaviour
{

    [SerializeField] LayerMask interactionLayers;
    [SerializeField] WeaponSO weaponSo;
    //[SerializeField] int damage = 34;
    [SerializeField] GameObject hitParticlesPrefab;
    [SerializeField] float maxRecoilDeltaDistance = 0.1f;
    [SerializeField] [Range(0.001f, 100f)] float recoilBounds;
    CinemachineVirtualCamera playerFollowCamera;
    Camera weaponCamera;
    CinemachineImpulseSource cinemachineImpulseSource;
    FirstPersonController firstPersonController;

    [SerializeField] float zoomedInFieldOfView = 20f;
    [SerializeField] float defaultFieldOfView = 70f;
    [SerializeField] float zoomedInRotationSpeed = 0.5f;
    [SerializeField] float cinemachineImpulseVelocity = 0.2f;
    float defaultRotationSpeed;
    StarterAssetsInputs starterAssetsInputs;
    ParticleSystem shotParticles;
    Animator animator;
    PlayerInventory playerInventory;
    PlayerHealth playerHealth;

   // GameObject zoomVignetteImage;
    Image zoomVignetteImage;

    Vector3 initialPosition;
    float shootingTimer = 0;
    

    void Awake()
    {
        starterAssetsInputs = GetComponentInParent<StarterAssetsInputs>();
        shotParticles = GetComponentInChildren<ParticleSystem>();
        animator = GetComponent<Animator>();
        cinemachineImpulseSource = GetComponent<CinemachineImpulseSource>();
        firstPersonController = GetComponentInParent<FirstPersonController>();
        playerInventory = GetComponentInParent<PlayerInventory>();
        playerHealth = FindFirstObjectByType<PlayerHealth>();
        weaponCamera = FindAnyObjectByType<WeaponCamera>().gameObject.GetComponent<Camera>();
        shootingTimer = 1f / weaponSo.FireRate;
        initialPosition = transform.localPosition;
        defaultRotationSpeed = firstPersonController.RotationSpeed;
    }

    void Start()
    {
        //playerFollowCamera = FindAnyObjectByType<CinemachineVirtualCamera>();
        zoomVignetteImage = FindAnyObjectByType<ZoomVignetteImage>()?.gameObject.GetComponent<Image>();
        //defaultFieldOfView = cinemachineVirtualCamera.m_Lens.FieldOfView;
        playerFollowCamera = FindFirstObjectByType<PlayerFollow>().gameObject.GetComponent<CinemachineVirtualCamera>();
    }

    void Update()
    {
        if(!playerHealth.IsDestroyed()) {
            if(CanShootDueToFireRate()) {
                ProcessShot();
            }
            MoveToInitialPosition();
            HandleZoom();
        }
    }

    void OnDestroy()
    {
        playerFollowCamera.m_Lens.FieldOfView = defaultFieldOfView;
        weaponCamera.fieldOfView = defaultFieldOfView;
        Color myColor = new Color(zoomVignetteImage.color.r,zoomVignetteImage.color.g,zoomVignetteImage.color.b,0f);
        zoomVignetteImage.color = myColor;
        firstPersonController.RotationSpeed = defaultRotationSpeed;
        if(weaponSo.canZoom) {
            //starterAssetsInputs.zoom = true;
        }
        Debug.Log("Destroyed");
    }

    void OnReload()
    {
        if(weaponSo.CurrentAmmoInMagazine == weaponSo.MaxAmmoInMagazine) return;
        int initialTotalAmmo = weaponSo.TotalAmmo;
        
        weaponSo.TotalAmmo -= (weaponSo.MaxAmmoInMagazine - weaponSo.CurrentAmmoInMagazine);

        if(weaponSo.TotalAmmo < 0) weaponSo.TotalAmmo = 0;
        int totalAmmoReloaded = initialTotalAmmo - weaponSo.TotalAmmo;

        
        weaponSo.CurrentAmmoInMagazine += totalAmmoReloaded;
        
        //weaponSo.CurrentAmmoInMagazine = weaponSo.MaxAmmoInMagazine;
        playerInventory.SetAmmoText();
    }

    void ProcessShot()
    {
        if (!starterAssetsInputs.shoot)
        {
            if (shotParticles.isPlaying)
            {
                shotParticles.Stop();
            }
            return;
        }

        if (weaponSo.CurrentAmmoInMagazine <= 0)
        {
            if (shotParticles.isPlaying)
            {
                shotParticles.Stop();
            }
            return;
        }

        if (!weaponSo.IsAutomatic)
        {
            HandleNonAutomaticAnimation();
        }
        else
        {
            HandleAutomaticAnimation();
        }

        HandleShotParticles();

        ShakeCamera();

        RaycastHit hit;
        Physics.Raycast(Camera.main.transform.position, Camera.main.transform.forward, out hit, Mathf.Infinity, interactionLayers, QueryTriggerInteraction.Ignore);

        if (hit.collider != null)
        {
            hit.collider.gameObject.GetComponent<EnemyHealth>()?.TakeDamage(weaponSo.Damage);
            HandleHitVFX(hit);
        }

        weaponSo.CurrentAmmoInMagazine--;
        playerInventory.SetAmmoText();

        shootingTimer = 0f;
        if (!weaponSo.IsAutomatic)
        {
            starterAssetsInputs.shoot = false;
        }
    }

    private void ShakeCamera()
    {
        cinemachineImpulseSource.DefaultVelocity.x = Random.Range(-cinemachineImpulseVelocity, cinemachineImpulseVelocity);
        cinemachineImpulseSource.DefaultVelocity.y = Random.Range(-cinemachineImpulseVelocity, cinemachineImpulseVelocity);
        cinemachineImpulseSource.GenerateImpulse();
    }

    void HandleZoom()
    {
        if(!weaponSo.canZoom) {
            //starterAssetsInputs.zoom = false;
            return;
        }

        if(starterAssetsInputs.zoom) {
            if(playerFollowCamera.m_Lens.FieldOfView > zoomedInFieldOfView) {
                playerFollowCamera.m_Lens.FieldOfView = zoomedInFieldOfView;
                weaponCamera.fieldOfView = zoomedInFieldOfView; 
                Color myColor = new Color(zoomVignetteImage.color.r,zoomVignetteImage.color.g,zoomVignetteImage.color.b,1f);
                zoomVignetteImage.color = myColor;
                firstPersonController.RotationSpeed = zoomedInRotationSpeed;
            } else if(playerFollowCamera.m_Lens.FieldOfView < defaultFieldOfView)
            {
                playerFollowCamera.m_Lens.FieldOfView = defaultFieldOfView;
                weaponCamera.fieldOfView = defaultFieldOfView;
                Color myColor = new Color(zoomVignetteImage.color.r,zoomVignetteImage.color.g,zoomVignetteImage.color.b,0f);
                zoomVignetteImage.color = myColor;
                firstPersonController.RotationSpeed = defaultRotationSpeed;
            }
            starterAssetsInputs.zoom = false;
            //Debug.Log("Zoomed");
        } 
        
    }

    public bool CanShootDueToFireRate()
    {
        if(shootingTimer < (1f / weaponSo.FireRate)) {
            shootingTimer += Time.deltaTime;
            return false;
        }
        else
        {
            return true;
        }    
    }

    void HandleShotParticles()
    {
        if(!weaponSo.IsAutomatic) {
            shotParticles?.Play();
        } else
        {
            if(starterAssetsInputs.shoot)
            {
                shotParticles.Play();
            } 
        }
    }
 
    void HandleHitVFX(RaycastHit hit)
    {
        GameObject hitParticlesObj = Instantiate(hitParticlesPrefab, hit.point, Quaternion.identity, hit.collider.gameObject.transform);
        ParticleSystem particles = hitParticlesObj.GetComponent<ParticleSystem>();
        particles.Play();
    }


    void HandleNonAutomaticAnimation()
    {
        animator?.ResetTrigger("Recoil");
        animator?.Play("Idle", 0 ,0f);
        animator?.SetTrigger("Recoil");
    }

    void HandleAutomaticAnimation()
    {
        Vector3 target;
        Vector3 newPos;
        if(starterAssetsInputs.shoot) {
            target = new Vector3(initialPosition.x + Random.Range(-recoilBounds, recoilBounds), initialPosition.y + Random.Range(-recoilBounds, recoilBounds), initialPosition.z);
            newPos = Vector3.MoveTowards(transform.localPosition, target, maxRecoilDeltaDistance);

        } else
        {
            newPos = Vector3.MoveTowards(transform.localPosition, initialPosition, maxRecoilDeltaDistance * Time.deltaTime);
        }
        transform.localPosition = newPos;
    } 

    void MoveToInitialPosition()
    {
        Vector3 newPos = Vector3.MoveTowards(transform.localPosition, initialPosition, (maxRecoilDeltaDistance*10) * Time.deltaTime);
        transform.localPosition = newPos;
    }

    
}
