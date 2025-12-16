using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;
using System;

public class GameManager : MonoBehaviour
{
    public static int score = 0;
    public static float timeElapsed;
    public static float startTime;
    bool hasTime = false;
    public bool isRecord = false;
    private float oldTime;
    public static Boolean win = false;

    public GameObject winScreen;
    public GameObject loseScreen;

    GameTimer timer;

    void Start()
    {
        Time.timeScale = 1f;
        timer = GameObject.Find("UI Canvas").GetComponent<GameTimer>();
        startTime = timer.remainingTime;
        score = 0;

        // This block checks and saves previous times. Disable for testing.
        
        if (PlayerPrefs.HasKey(SceneManager.GetActiveScene().name + "Time")){
            oldTime = PlayerPrefs.GetFloat(SceneManager.GetActiveScene().name + "Time");
            hasTime = true;
        }
        
        PlayerPrefs.SetFloat(SceneManager.GetActiveScene().name + "Time", timeElapsed);
        PlayerPrefs.SetInt(SceneManager.GetActiveScene().name + "Score", score);
        PlayerPrefs.SetFloat(SceneManager.GetActiveScene().name + "Limit", startTime);
    }
    
    void Update()
    {
        timeElapsed = startTime - timer.remainingTime;

        // Testing block
        
        PlayerPrefs.SetFloat(SceneManager.GetActiveScene().name + "Time", timeElapsed);
        PlayerPrefs.SetInt(SceneManager.GetActiveScene().name + "Score", score);
        Debug.Log(PlayerPrefs.GetFloat(SceneManager.GetActiveScene().name + "Time"));
        Debug.Log(PlayerPrefs.GetInt(SceneManager.GetActiveScene().name + "Score"));
        
    }

    public void GameOver()
    {
        // Slow game time
        Time.timeScale = .5f;
        
        // Show Game Over screen
        loseScreen.SetActive(true);

        // Restart scene for testing
        //StartCoroutine(SceneReloadTimer());
    }
    
    public void GameWin()
    {
        // Freeze game time
        Time.timeScale = 0f;

        win = true;

        // Show Victory screen
        winScreen.SetActive(true);

        // Save score and time
        if (hasTime) { // If an old time was recorded
            if (timeElapsed <= oldTime) { // If the new time was faster
                PlayerPrefs.SetFloat(SceneManager.GetActiveScene().name + "Time", timeElapsed);
                PlayerPrefs.SetInt(SceneManager.GetActiveScene().name + "Score", score);
                // New Record bool
                isRecord = true;
            } else { // If the new time was slower
                PlayerPrefs.SetFloat(SceneManager.GetActiveScene().name + "Time", oldTime);
            }
        } else if (!hasTime) { // If there was no previously recorded time
            PlayerPrefs.SetFloat(SceneManager.GetActiveScene().name + "Time", timeElapsed);
            PlayerPrefs.SetInt(SceneManager.GetActiveScene().name + "Score", score);
        }

        // Restart scene for testing
        //StartCoroutine(SceneReloadTimer());
    }

    IEnumerator SceneReloadTimer()
    {
        yield return new WaitForSecondsRealtime(2f);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    IEnumerator EndTimer()
    {
        yield return new WaitForSecondsRealtime(2f);
        Time.timeScale = 0f;
    }
}
