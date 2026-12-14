using UnityEngine;

public class Player_Bow : MonoBehaviour
{
    public Transform launchpoint;
    public GameObject arrowprefab;
    private Vector2 aimdire = Vector2.right;
    private float shoottimer ;
    private float cooldowntimer = 1.5f;
    


    // Update is called once per frame
    void Update()
    {
        HandleArrow();
        if (Input.GetKeyDown(KeyCode.X) && shoottimer<=0)
        {
        Shoot();
        }
    }

    public void HandleArrow()
    {
        shoottimer -= Time.deltaTime;
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");
        if(horizontal!=0 || vertical != 0)
        {
            aimdire = new Vector2(horizontal, vertical).normalized;
        }

    }

    public void Shoot()
    {
        Arrow arrow =Instantiate(arrowprefab, launchpoint.position, Quaternion.identity).GetComponent<Arrow>();
        arrow.direction = aimdire;
        shoottimer = cooldowntimer;
    }

   
}
