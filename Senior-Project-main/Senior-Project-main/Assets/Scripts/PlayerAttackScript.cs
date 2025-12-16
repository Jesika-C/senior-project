using JetBrains.Annotations;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAttackScript : MonoBehaviour
{
    public Transform attackPoint;
    public float attackRange = 0.5f;
    public LayerMask enemyLayer;
    public int damage = 1;
    public float attackRate = 2f;
    public float nextAttackTime = 0f;
    public Animator anim;

    void Awake()
    {
        anim = this.GetComponent<Animator>();
    }
    void Update()
    {/*
        if (Input.GetKeyDown(KeyCode.J))
        {
            if (Time.time >= nextAttackTime)
            {
                anim.SetTrigger("isAttack");
                Attack();
                nextAttackTime = Time.time + 1f / attackRate;
            }
        }*/
    }

    void Attack()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayer);

        foreach (Collider2D enemy in hitEnemies)
            enemy.GetComponent<EnemyHealthScript>()?.TakeDamage(damage);
    }

    void OnAttack(InputValue value)
    {
        if (Time.time < nextAttackTime) return;

        if (value.isPressed)
        {       
            anim.SetTrigger("isAttack");
            Attack();
            
            nextAttackTime = Time.time + 1f / attackRate;  
        }
          
    }
}
