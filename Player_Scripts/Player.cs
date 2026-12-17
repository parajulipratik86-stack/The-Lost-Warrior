using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.XR;

public class Player : MonoBehaviour
{
    
    public float knockbackforce = 5f;
   
    
    public Rigidbody2D rb;
    public Animator anim;
    
    private bool isKnockbacked;
    public Player_Combact com;
    public bool shoot;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            com.Attack();
        }
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
    }

    
    void FixedUpdate()
    {
        if (shoot)
        {
            rb.linearVelocity = Vector2.zero;
        }
        else if (isKnockbacked == false)
        {
            float horizontal = Input.GetAxis("Horizontal");
            float vertical = Input.GetAxis("Vertical");
            float hori = Input.GetAxisRaw("aim1");
            float veri = Input.GetAxisRaw("aim2");

            if (horizontal > 0 && transform.localScale.x < 0 ||
                horizontal < 0 && transform.localScale.x > 0)
            {

                StatsSystem.Instance.facingdirection *= 1;
                transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);

            }
            if (hori > 0 && transform.localScale.x < 0 ||
                hori < 0 && transform.localScale.x > 0)
            {

                StatsSystem.Instance.facingdirection *= 1;
                transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);

            }
            anim.SetFloat("horizontal", Mathf.Abs(horizontal));
            anim.SetFloat("vertical", Mathf.Abs(vertical));
            rb.linearVelocity = new Vector2(horizontal, vertical) * StatsSystem.Instance.speed;
        }

    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Vector2 direction = (transform.position - collision.transform.position).normalized;
            rb.linearVelocity = Vector2.zero;
            rb.AddForce(direction * knockbackforce, ForceMode2D.Impulse);
        }
    }

    

    public void Knockback(Transform enemy,float force)
    {
        isKnockbacked = true;
        Vector2 direction = (transform.position - enemy.position).normalized;
        rb.linearVelocity = direction*force;
        StartCoroutine(KnockBAckCounter());
    }
     IEnumerator KnockBAckCounter()
    {
        yield return new WaitForSeconds(0.5f);
        rb.linearVelocity = Vector2.zero;
        isKnockbacked = false;
    }
    
    
}
