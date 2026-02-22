using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int totalIntelligence;
    private int collectedIntelligence = 0;

    public TMP_Text intelText;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        totalIntelligence = FindObjectsOfType<IntelligenceItem>().Length;
        UpdateUI();
    }

    public void AddIntelligence()
    {
        collectedIntelligence++;
        UpdateUI();

        if (collectedIntelligence >= totalIntelligence)
        {
            MissionComplete();
        }
    }

    void UpdateUI()
    {
        intelText.text = "Intelligence: " + collectedIntelligence + " / " + totalIntelligence;
    }

void MissionComplete()
{
    Debug.Log("All Intel Collected! Head to Extraction.");

    ExtractionPoint extraction = FindObjectOfType<ExtractionPoint>();
    if (extraction != null)
    {
        extraction.UnlockExtraction();
    }
}
}