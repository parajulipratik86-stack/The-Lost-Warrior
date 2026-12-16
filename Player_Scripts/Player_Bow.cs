using System.Security;
using UnityEngine;

public class Player_Bow : MonoBehaviour
{
    public Transform launchpoint;
    public GameObject arrowprefab;
    private Vector2 aimdire = Vector2.right;
    private float shoottimer ;
    private float cooldowntimer = 1.5f;
    public Animator anim;
    public Player player;


    // Update is called once per frame
    void Update()
    {
        HandleArrow();
        if (Input.GetKeyDown(KeyCode.X) && shoottimer<=0)
        {
            player.shoot = true;
            anim.SetBool("isShooting", true);
        
        }
    }


    private void OnEnable()
    {
        anim.SetLayerWeight(0, 0);
        anim.SetLayerWeight(1, 1);
    }

    private void OnDisable()
    {
        anim.SetLayerWeight(0, 1);
        anim.SetLayerWeight(1, 0);
    }

    public void HandleArrow()
    {
        shoottimer -= Time.deltaTime;
        float horizontal = Input.GetAxisRaw("aim1");
        float vertical = Input.GetAxisRaw("aim2");

        float hori = Input.GetAxisRaw("Horizontal");
        float ver = Input.GetAxisRaw("Vertical");

        if (horizontal > 0 && transform.localScale.x < 0 ||
                horizontal < 0 && transform.localScale.x > 0)
        {
            StatsSystem.Instance.facingdirection *= 1;
            transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);

        }
        if (horizontal!=0 || vertical != 0 )
        {
            aimdire = new Vector2(horizontal, vertical).normalized;
            anim.SetFloat("aimX", aimdire.x);
            anim.SetFloat("aimY", aimdire.y);
        }
        else if (hori != 0 || ver != 0)
        {
            aimdire = new Vector2(hori, ver).normalized;
            anim.SetFloat("aimX", aimdire.x);
            anim.SetFloat("aimY", aimdire.y);
        }

    }

    public void Shoot()
    {
        if (shoottimer <= 0)
        {
            Arrow arrow = Instantiate(arrowprefab, launchpoint.position, Quaternion.identity).GetComponent<Arrow>();
            arrow.direction = aimdire;
            shoottimer = cooldowntimer;
        }
        anim.SetBool("isShooting", false);
        player.shoot = false;
    }

   
}
