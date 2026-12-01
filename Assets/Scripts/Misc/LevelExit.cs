using System.Collections;
using UnityEngine;

public class LevelExit : MonoBehaviour
{
    [SerializeField] float emissionIntensityChangeSpeed = 0.2f;
    [SerializeField] float maxEmissionIntensity = 9f;
    [SerializeField] Color emissionColor;
    GameManager gameManager;

    MeshRenderer mr;
    BoxCollider exitTeigger;

    float currentEmissionIntensity = 0.0f;

    void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();
        exitTeigger = GetComponent<BoxCollider>();
        mr = GetComponentInChildren<MeshRenderer>();
        mr.material.SetColor("_EmissionColor", emissionColor * currentEmissionIntensity);

        
    }

    void OnEnable()
    {
          
    }

    private void OnTriggerEnter(Collider other) {
        if(other.CompareTag("Player")) {
            gameManager.LoadNextScene();  
        }
    }

    public void MakeExitEnabled()
    {
        Debug.Log("Exit enableed");
        exitTeigger.enabled = true;
        //mr.material.SetTexture("_EmissionMap", Texture2D.whiteTexture);
        mr.material.EnableKeyword("_EMISSION");
        StartCoroutine(AlphaChangeRoutine());
    }

    IEnumerator AlphaChangeRoutine()
    {
        //Color emissionColor = 
        while(currentEmissionIntensity < maxEmissionIntensity)
        {
            currentEmissionIntensity += emissionIntensityChangeSpeed * Time.deltaTime;
            mr.material.SetColor("_EmissionColor", emissionColor * currentEmissionIntensity);
            yield return new WaitForEndOfFrame();
        }
    }
}
