using UnityEngine;

public class EnemyHealthScript : MonoBehaviour
{
    public int health = 1;
    //GameManager gm;

    void Awake()
    {
        //gm = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        Debug.Log(gameObject.name + "has" + health + "health left");

        if (health <= 0)
        {
            Debug.Log("I died");
            Die();
        }
    }

    void Die()
    {
        GameManager.score += 1;
        Destroy(gameObject);
    }
}
