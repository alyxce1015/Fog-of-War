using UnityEngine;
using TMPro;

public class CountdownManager : MonoBehaviour
{
    public TMP_Text countdownText;
    public float countdownTime = 3f;

    private float timer;
    private bool hasStartedGame = false;

    void Start()
    {
        Time.timeScale = 0f;
        timer = countdownTime;
    }

    void Update()
    {
        if (hasStartedGame)
            return;

        timer -= Time.unscaledDeltaTime;

        if (timer > 0)
        {
            countdownText.text = Mathf.Ceil(timer).ToString();
        }
        else
        {
            countdownText.text = "GO!";
            hasStartedGame = true;
            StartCoroutine(StartGameAfterDelay());
        }
    }

    System.Collections.IEnumerator StartGameAfterDelay()
    {
        yield return new WaitForSecondsRealtime(1f); // uses real time
        countdownText.gameObject.SetActive(false);
        Time.timeScale = 1f;
    }
}