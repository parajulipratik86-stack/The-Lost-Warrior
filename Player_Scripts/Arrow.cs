 using UnityEngine;
using UnityEngine.XR;


public class Arrow : MonoBehaviour
{
    public Rigidbody2D rb;
    public Vector2 direction = Vector2.right;
    public float speed;
    public int lifespan = 2;
    public LayerMask enemylayer;
    public LayerMask obstaclelayer;

    public SpriteRenderer sr;
    public Sprite burriedsprite;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb.linearVelocity = direction * speed;
        RotateArrow();
        Destroy(gameObject, lifespan);
    }

    public void RotateArrow()
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if ((enemylayer.value & (1 << collision.gameObject.layer)) > 0)
        {
            collision.gameObject.GetComponent<Enemy_Health>().ChangeHealth(-StatsSystem.Instance.damage);
            collision.gameObject.GetComponent<enemy_knockback>().KnockBack(transform, StatsSystem.Instance.knockbackforce, StatsSystem.Instance.knockbacktime, StatsSystem.Instance.stuntime);
            AttachToTarget(collision.gameObject.transform);
        }
        else if ((obstaclelayer.value & (1 << collision.gameObject.layer)) > 0)
        {
            AttachToTarget(collision.gameObject.transform);
        }
    }
    public void AttachToTarget(Transform target)
    {
        sr.sprite = burriedsprite;
        rb.linearVelocity = Vector2.zero;
        rb.bodyType = RigidbodyType2D.Kinematic;
        transform.SetParent(target);

    }

}
