using UnityEngine;
using UnityEngine.UI;        // For Slider
using UnityEngine.SceneManagement;  // For LoadScene

public class PlayerDetection : MonoBehaviour
{
    [Header("Detection Settings")]
    public float detectionTime = 2f; // Seconds to fully detect
    [Tooltip("Optional UI Slider to show detection progress")]
    public Slider detectionSlider;

    private float currentDetection = 0f;
    public bool isDetected = false;

    [Header("Scene Settings")]
    [Tooltip("Name of the scene to load when player is detected")]
    public string loseSceneName = "LoseScene";

    void Update()
    {
        // Update slider if assigned
        if (detectionSlider != null)
        {
            detectionSlider.value = currentDetection / detectionTime;
        }

        // Fully detected
        if (currentDetection >= detectionTime && !isDetected)
        {
            isDetected = true;
            Debug.Log("PLAYER FULLY DETECTED!");
            
            // Load lose scene
            if (!string.IsNullOrEmpty(loseSceneName))
            {
                SceneManager.LoadScene(loseSceneName);
            }
        }
    }

    // Called by guards to increase detection
    public void IncreaseDetection(float amount)
    {
        if (isDetected) return;

        currentDetection += amount * Time.deltaTime;
        currentDetection = Mathf.Min(currentDetection, detectionTime);
    }

    // Called by guards to decrease detection
    public void DecreaseDetection(float amount)
    {
        if (isDetected) return;

        currentDetection -= amount * Time.deltaTime;
        currentDetection = Mathf.Max(currentDetection, 0f);
        Debug.Log("Detection: " + currentDetection.ToString("F2"));
    }

    // Optional: Reset detection (useful if player respawns)
    public void ResetDetection()
    {
        currentDetection = 0f;
        isDetected = false;

        if (detectionSlider != null)
        {
            detectionSlider.value = 0f;
        }
    }
}