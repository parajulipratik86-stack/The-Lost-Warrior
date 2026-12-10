using System.Collections;
using UnityEngine;

public class enemy_knockback : MonoBehaviour
{

    private Rigidbody2D rb;
    private Enemy en;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        en = GetComponent<Enemy>();
    }


    public void KnockBack(Transform playertransform, float knockbackforce,float knockbacktime,float stuntime)
    {
        en.ChangeState(EnemyState.Knockback);
        StartCoroutine(Stuntimer(knockbacktime,stuntime));
        Vector2 direction = (transform.position-playertransform.position).normalized;
        rb.linearVelocity = direction * knockbackforce;
    }

    IEnumerator Stuntimer(float knockbacktime,float stuntime)
    {
        yield return new WaitForSeconds(knockbacktime);
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(stuntime);
        en.ChangeState(EnemyState.Idle);
    }
}
