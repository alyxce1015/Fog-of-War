using UnityEngine;
using UnityEngine.SceneManagement;

public class ExtractionPoint : MonoBehaviour
{
    private bool playerInRange = false;
    private bool extractionUnlocked = false;

    public GameObject prompt;

    void Start()
    {
        if (prompt != null)
            prompt.SetActive(false);
    }

    void Update()
    {
        if (!extractionUnlocked)
            return;

        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Escape();
        }
    }

    public void UnlockExtraction()
    {
        extractionUnlocked = true;
    }

    void Escape()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("WinScene");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && extractionUnlocked)
        {
            playerInRange = true;
            if (prompt != null)
                prompt.SetActive(true);
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            if (prompt != null)
                prompt.SetActive(false);
        }
    }
}