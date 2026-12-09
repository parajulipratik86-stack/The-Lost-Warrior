using System;
using UnityEditor.Tilemaps;
using UnityEngine;
using UnityEngine.XR;

public class Enemy : MonoBehaviour
{
    public float attackcooldown=2f;
    
    public float speed = 5f;
    public float range = 1.2f;
    private float attacktimer;
    public float detectrange=5f;
    public Transform detectionPoint;
    public LayerMask playerLayer;

    private int facingint=1;
    public Animator anim;
    
    public Rigidbody2D rb;
    public Transform player;
    private EnemyState enemystate;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        ChangeState(EnemyState.Idle);

    }

    // Update is called once per frame
    void Update()
    {
        if (enemystate != EnemyState.Knockback)
        {
            CheckForPlayer();
            if (attacktimer > 0)
            {
                attacktimer -= Time.deltaTime;
            }
            if (enemystate == EnemyState.Chasing)
            {
                Chase();
            }

            else if (enemystate == EnemyState.Attacking)
            {
                rb.linearVelocity = Vector2.zero;
            }
        }
    }

    void Chase()
    {
        
        if (player.position.x > transform.position.x && facingint == 1 ||
                player.position.x < transform.position.x && facingint == -1)
        {
            Flip();
        
        }

        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;
    }
    private void Flip()
    {
        facingint *= -1;
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }


    private void CheckForPlayer()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(detectionPoint.position, detectrange, playerLayer);

        if (hits.Length > 0)
        {
            player = hits[0].transform;

            if (Vector2.Distance(transform.position, player.position) <= range && attacktimer <= 0)
            {
                attacktimer = attackcooldown;

                ChangeState(EnemyState.Attacking);
            }
            else if (Vector2.Distance(transform.position, player.position) > range && enemystate!= EnemyState.Attacking )
            {
                ChangeState(EnemyState.Chasing);

            }
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
            ChangeState(EnemyState.Idle);
        
        }
    }
    
    
    public void ChangeState(EnemyState newState)
    {
        if(enemystate== EnemyState.Idle)
        {
            anim.SetBool("isIdle", false);
        }
        else if (enemystate == EnemyState.Chasing)
        {
            anim.SetBool("IsMoving", false);
        }
        else if (enemystate == EnemyState.Attacking)
        {
            anim.SetBool("IsAttacking", false);
        }
        enemystate = newState;
        if (enemystate == EnemyState.Idle)
        {
            anim.SetBool("isIdle", true);
        }
        else if (enemystate == EnemyState.Chasing)
        {
            anim.SetBool("IsMoving", true);
        }
        else if (enemystate == EnemyState.Attacking)
        {
            anim.SetBool("IsAttacking", true);
        }
    }
    
}
public enum EnemyState
{
    Idle,
    Chasing,
    Attacking,
    Knockback,
}
