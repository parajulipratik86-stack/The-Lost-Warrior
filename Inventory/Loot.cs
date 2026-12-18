using System;
using UnityEngine;

public class Loot : MonoBehaviour
{
    public SpriteRenderer sr;
    public ItemSo itemSO;
    public Animator anim;
    public bool canBePicked = true;


    public int quantity;
    public static event Action<ItemSo, int> OnLooted;

    private void OnValidate()
    {
        if (itemSO == null)
        {
            return;
        }
        UpdateAppear();


    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && canBePicked)
        {
            
            anim.Play("pickup");
            OnLooted?.Invoke(itemSO, quantity);
            Destroy(gameObject,.5f);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            canBePicked = true;
        }
    }

    private void UpdateAppear()
    {
        sr.sprite = itemSO.icon;
        this.name = itemSO.itemName;
    }

    public void Initz(ItemSo itemSO,int quantity)
    {
        this.itemSO = itemSO;
        this.quantity = quantity;
        canBePicked = false;
        UpdateAppear();
    }
}
