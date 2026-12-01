using System.Text;
using TMPro;
using UnityEngine;

public class LoadingText : MonoBehaviour
{
    [SerializeField] float updateTextTime = 0.5f;

    [SerializeField] TextMeshProUGUI loadingText;

    [SerializeField] int maxNumberOfDots = 3;
    int currentNumberOfDots = 0;
    
    float timeSinceLastUpdate = 0f;
    

    void Awake()
    {
        //loadingText = GetComponentInChildren<TextMeshProUGUI>();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        UpdateText();
    }

    void UpdateText()
    {
        timeSinceLastUpdate += Time.deltaTime;
        if(timeSinceLastUpdate >= updateTextTime)
        {
            StringBuilder stringBuilder = new StringBuilder("Loading");
            for(int i = 0; i < currentNumberOfDots % (maxNumberOfDots + 1); i++) {
                stringBuilder.Append(".");
            }
            loadingText.text = stringBuilder.ToString();
            currentNumberOfDots++;
            timeSinceLastUpdate = 0;
        }
    }
}
