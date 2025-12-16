using UnityEngine;
using TMPro;
using System;

public class GameTimer : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] public float remainingTime = 15f;

    GameManager gm;

    void Awake()
    {
        gm = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    void Update()
    {
        if (remainingTime > 0)
        {
            remainingTime -= Time.deltaTime;
            if (remainingTime <= 10f)
            {
                timerText.color = Color.red;
                if (Mathf.FloorToInt(remainingTime) % 2 == 0)
                {
                    timerText.color = Color.white;
                }
            }
        }
        else if (remainingTime <= 0)
        {
            remainingTime = 0;
            // Game Over
            gm.GameOver();
        }
        int minutes = Mathf.FloorToInt(remainingTime / 60);
        int seconds = Mathf.FloorToInt(remainingTime % 60);
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }
}
