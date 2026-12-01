using System.Collections;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] float reloadDelay = 0.5f;
    [SerializeField] GameObject loadingOverlay;

    LevelExit levelExit;

    int numberOfEnemiesLeft = 0;

    void Awake()
    {
        /*if(!instance)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        } else
        {
            Destroy(gameObject);
        }*/
    }

    void Start()
    {
        Debug.Log("Game Manager Start");
        levelExit = FindFirstObjectByType<LevelExit>(FindObjectsInactive.Include);

        numberOfEnemiesLeft = FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None).Length;

        SpawnGate[] gates = FindObjectsByType<SpawnGate>(FindObjectsSortMode.None);
        int maxNumberOfSpawnedEnemies = gates[0].GetMaxSpawnedRobots();
        numberOfEnemiesLeft += (gates.Length * maxNumberOfSpawnedEnemies);
        Debug.Log("Total Enemies:" + numberOfEnemiesLeft);
    }

    /*void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }*/

    /*void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
         Debug.Log("OnSceneLoaded вызван, ищем LoadingText...");
        loadingOverlay = FindAnyObjectByType<LoadingText>(FindObjectsInactive.Include);
        Debug.Log("loadingOverlay найден: " + (loadingOverlay != null));
    }*/

    public void OnEnemyDestroy()
    {
        numberOfEnemiesLeft--;
        Debug.Log("Enemies left: " + numberOfEnemiesLeft);
        if(numberOfEnemiesLeft <= 0)
        {   Debug.Log("Enabling exit");
            levelExit.MakeExitEnabled();
        }
    }

    public void LoadNextScene()
    {
        
        loadingOverlay.gameObject.SetActive(true);
        StartCoroutine(LoadNextSceneJob());
    }

    public void ReloadScene()
    {
        loadingOverlay.gameObject.SetActive(true);
        StartCoroutine(ReloadSceneJob());
    }

    IEnumerator ReloadSceneJob()
    {
        yield return new WaitForSecondsRealtime(reloadDelay);
        AsyncOperation op;
        op = SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().buildIndex, LoadSceneMode.Single);
    }

    IEnumerator LoadNextSceneJob()
    {
        yield return new WaitForSecondsRealtime(reloadDelay);
        SceneManager.LoadSceneAsync((SceneManager.GetActiveScene().buildIndex + 1) % SceneManager.sceneCountInBuildSettings, LoadSceneMode.Single);
    }


}
