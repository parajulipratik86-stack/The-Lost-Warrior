using UnityEngine;

public class ShopKeeper : MonoBehaviour
{
    public Animator anim;
    private bool playerinrange;
    public CanvasGroup Shop;
    private bool isopen;

    private void Update()
    {
        if (playerinrange)
        {
            if (Input.GetKeyDown(KeyCode.Q))
            {
                if (!isopen)
                {
                    isopen = true;
                    Time.timeScale = 0;
                    Shop.alpha = 1;
                    Shop.blocksRaycasts = true;
                    Shop.interactable = true;
                }
                else
                {
                    Time.timeScale = 1;
                    isopen = false;
                    Shop.alpha = 0;
                    Shop.blocksRaycasts = false;
                    Shop.interactable = false;
                }
            }
        }
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.SetBool("playerinrange", true);
            playerinrange = true;

        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.SetBool("playerinrange", false);
            playerinrange = false;

        }
    }
}
