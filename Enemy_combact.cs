using UnityEngine;

public class Enemy_combact : MonoBehaviour
{
    private int damage= 1;
    public Transform attackpoint;
    public float weaponrange;
    public LayerMask playerLayer;
    public float knockbackforce = 2f;

    
    void Attack()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackpoint.position, weaponrange, playerLayer);
        if (hits.Length > 0)
        {
            hits[0].GetComponent<PlayerHealth>().ChangeHealth(-damage);
            hits[0].GetComponent<Player>().Knockback(transform,knockbackforce);

        }

    }
}
