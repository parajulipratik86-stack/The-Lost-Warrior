using System;
using System.Collections.Generic;
using UnityEngine;

public class ShopKeeper : MonoBehaviour
{
    public static ShopKeeper currenshopkeeper;
    public Animator anim;
    private bool playerinrange;
    public CanvasGroup Shop;
    private bool isopen;
    public ShopManager shopman;
    [SerializeField] private List<ShopItems> shopItems;
    [SerializeField] private List<ShopItems> shopWeapons;
    [SerializeField] private List<ShopItems> shopArmour;
    public static event Action<ShopManager, bool> OnShopStateChanged;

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
                    OnShopStateChanged?.Invoke(shopman, true);
                    currenshopkeeper = this;
                    Shop.blocksRaycasts = true;
                    Shop.interactable = true;
                    OpenItemShop();
                }
                else
                {
                    Time.timeScale = 1;
                    isopen = false;
                    Shop.alpha = 0;
                    OnShopStateChanged?.Invoke(shopman, false);
                    currenshopkeeper = null;
                    Shop.blocksRaycasts = false;
                    Shop.interactable = false;
                }
            }
        }
        
    }

    public void OpenItemShop()
    {
        shopman.ArrangeShopItems(shopItems);
    }
    public void OpenWeaponShop()
    {
        shopman.ArrangeShopItems(shopWeapons);
    }
    public void OpenArmourShop()
    {
        shopman.ArrangeShopItems(shopArmour);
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
