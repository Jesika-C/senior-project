using UnityEngine;

public class Goal : MonoBehaviour
{
    GameManager gm;
    public CircleCollider2D circ;
    public Rigidbody2D rb;
    GameTimer timer;
    
    void Awake()
    {
        gm = GameObject.Find("Game Manager").GetComponent<GameManager>();
        circ = GetComponent<CircleCollider2D>();
        rb = GetComponent<Rigidbody2D>();
        timer = GameObject.Find("UI Canvas").GetComponent<GameTimer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((collision.gameObject.tag == "Player") && (Time.timeScale == 1f))
        {
            Debug.Log("Win");
            gm.GameWin();
            Time.timeScale = 0f;
        }
    }
}
