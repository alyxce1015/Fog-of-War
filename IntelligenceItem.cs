using UnityEngine;
using TMPro;

public class IntelligenceItem : MonoBehaviour
{
    private bool playerInRange = false;

    [Header("UI")]
    public GameObject collectPrompt;

    void Start()
    {
        if (collectPrompt != null)
            collectPrompt.SetActive(false);
    }

    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Collect();
        }
    }

    void Collect()
    {
        GameManager.Instance.AddIntelligence();
        Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;

            if (collectPrompt != null)
                collectPrompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;

            if (collectPrompt != null)
                collectPrompt.SetActive(false);
        }
    }
}