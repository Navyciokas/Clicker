using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;

    [SerializeField]
    private TextMeshProUGUI clickText;
    private TextMeshProUGUI clicksPSText;

    void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Debug.LogWarning("More than one UI detected");
            Destroy(gameObject);
        }
    }

    void Start()
    {
        
    }

    

    public void UpdateClicks(int clicks, int clicksPS){
        clickText.text = clicks.ToString();
        clicksPSText.text = clicksPS.ToString();
    }
}
