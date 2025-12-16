using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;


public class PlayerHealth : MonoBehaviour
{
    public int playerHealth = 3;
    public int enemyLayer;
    public Animator anim;
    private PlayerMovement playerMovement;
    public bool wasHit = false;
    public CapsuleCollider2D cap;
    private PlayerAttackScript attack;
    private float iFrameDuration;
    GameManager gm;
    public GameObject heart0, heart1, heart2;
    
    void Awake()
    {
        Physics2D.IgnoreLayerCollision(7, 6, false);
        enemyLayer = LayerMask.NameToLayer("Enemy");
        anim = GetComponent<Animator>();
        playerMovement = GetComponent<PlayerMovement>();
        cap = GetComponent<CapsuleCollider2D>();
        attack = GetComponent<PlayerAttackScript>();
        gm = GameObject.Find("Game Manager").GetComponent<GameManager>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.layer == enemyLayer)
        {
            playerHealth -= 1;

            if (playerHealth > 0)
            {
                if (playerHealth == 2)
                    heart2.SetActive(false);
                else if (playerHealth == 1)
                    heart1.SetActive(false);
                //damage anim
                anim.SetBool("isHit", true);
                StartCoroutine(Invulnerability());
                Vector2 hitDirection = transform.position - collision.transform.position;
                hitDirection = new Vector2(hitDirection.x, 0f).normalized;


                //invincibility frames & knockback?
                transform.GetComponent<PlayerMovement>().Knockback(hitDirection);

                anim.SetBool("isHit", false);
            }
            else
            {
                heart0.SetActive(false);
                //disable player movement
                playerMovement.enabled = false;
                attack.enabled = false;

                //  cap.enabled = false;


                StartCoroutine("DeathAnim");
                gm.GameOver();


                //death animation
                /* anim.SetBool("isDead", true);


                 Destroy(gameObject);
                 SceneManager.LoadScene("PlayerHealthTest");*/
            }

        }
    }

/*
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == enemyLayer)
        {
            playerHealth -= 1;

            if (playerHealth > 0)
            {
                //damage anim
                anim.SetBool("isHit", true);
                StartCoroutine(Invulnerability());
                Vector2 hitDirection = transform.position - collision.transform.position;
                hitDirection = new Vector2(hitDirection.x, 0f).normalized;


                //invincibility frames & knockback?
                transform.GetComponent<PlayerMovement>().Knockback(hitDirection);

                anim.SetBool("isHit", false);
            }
            else
            {
                //disable player movement
                playerMovement.enabled = false;
                //  cap.enabled = false;


                StartCoroutine("DeathAnim");
            }

        }
    }*/

    private IEnumerator Invulnerability()
    {
        Physics2D.IgnoreLayerCollision(7, 6, true);
        yield return new WaitForSeconds(1f);
        Physics2D.IgnoreLayerCollision(7, 6, false);

    }


    IEnumerator DeathAnim()
    {
        Physics2D.IgnoreLayerCollision(7, 6, true);
        anim.SetTrigger("isDead");
        yield return new WaitForSeconds(4f);
        SceneManager.LoadScene("DemoScene");
    }

}
