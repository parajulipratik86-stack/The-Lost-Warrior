using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Player_Combact : MonoBehaviour
{
    public Animator anim;
    private float timer;
    public int damage = 1;
    public float knockbacktime = .3f;
    public float stuntime = .3f;

    public float Cooldown;
    public int knockbackforce = 10;
    public Transform attackpoint;
    public float attckrange = 1f;
    public LayerMask enemylayer;

    private void Update()
    {
        if (timer > 0)
        {

        timer -= Time.deltaTime;
        }
    }

    public void Attack()
    {
        if (timer <=0)
        {
            anim.SetBool("isAttacking", true);
            
                timer = Cooldown;
        }
    }
    public void DealDamage()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackpoint.position, attckrange, enemylayer);
        if (enemies.Length > 0)
        {
            enemies[0].GetComponent<Enemy_Health>().ChangeHealth(-damage);
            enemies[0].GetComponent<enemy_knockback>().KnockBack(transform,knockbackforce,knockbacktime,stuntime);


        }
    }

    public void FinishedAttcking()
    {
        

        anim.SetBool("isAttacking", false);
        
    }
}
