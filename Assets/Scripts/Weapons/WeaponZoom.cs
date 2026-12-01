using StarterAssets;
using UnityEngine;

public class WeaponZoom : MonoBehaviour
{
    [SerializeField] WeaponSO weaponSo;
    [SerializeField] float zoomedInFieldOfView = 20f;
    float defaultFieldOfView;

    StarterAssetsInputs starterAssetsInputs;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        defaultFieldOfView = Camera.main.fieldOfView;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void HandleZoom()
    {
        if(!weaponSo.canZoom) return;

        if(starterAssetsInputs.zoom) {
            Camera.main.fieldOfView = zoomedInFieldOfView; 
        } else
        {
            Camera.main.fieldOfView = defaultFieldOfView;
        }
        
    }
}
