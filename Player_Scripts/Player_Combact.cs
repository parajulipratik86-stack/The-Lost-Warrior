using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Player_Combact : MonoBehaviour
{
    public Animator anim;
    private float timer;
    
    

    public float Cooldown;
    
    public Transform attackpoint;
    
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
        
        Collider2D[] enemies = Physics2D.OverlapCircleAll(attackpoint.position, StatsSystem.Instance.attckrange, enemylayer);
        if (enemies.Length > 0)
        {
            enemies[0].GetComponent<Enemy_Health>().ChangeHealth(-StatsSystem.Instance.damage);
            enemies[0].GetComponent<enemy_knockback>().KnockBack(transform, StatsSystem.Instance.knockbackforce, StatsSystem.Instance.knockbacktime, StatsSystem.Instance.stuntime);
            StatsSystem.Instance.damage += 1;


        }
        
    }

    public void FinishedAttcking()
    {
        

        anim.SetBool("isAttacking", false);
        
    }
}
