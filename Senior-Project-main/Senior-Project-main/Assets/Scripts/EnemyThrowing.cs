using UnityEngine;

public class EnemyThrowing : MonoBehaviour
{
    public GameObject arrow;
    public Transform arrowPos;

    private float timer;
    [SerializeField] float attackTime = 1f;
    private GameObject player;
    private bool facingLeft = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (facingLeft && player.transform.position.x > transform.position.x)
        {
            FlipSpriteAndSpawner();
        }
        else if (!facingLeft && player.transform.position.x < transform.position.x)
        {
            FlipSpriteAndSpawner();
        }



        float distance = Vector2.Distance(transform.position, player.transform.position);
        //Debug.Log(distance);

        if (distance < 20)
        {
            timer += Time.deltaTime;
        }

        if (timer > attackTime)
            {
                timer = 0;
                shoot();
            }
    }

    void shoot()
    {
        Instantiate(arrow, arrowPos.position, Quaternion.identity);
    }

    void FlipSpriteAndSpawner()
    {
        facingLeft = !facingLeft;

        Vector3 localScale = transform.localScale;
        
        localScale.x *= -1f;

        transform.localScale = localScale;
    }
}
