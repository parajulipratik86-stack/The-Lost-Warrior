using System;
using UnityEngine;

public class Loot : MonoBehaviour
{
    public SpriteRenderer sr;
    public ItemSo itemSO;
    public Animator anim;

    public int quantity;
    public static event Action<ItemSo, int> OnLooted;

    private void OnValidate()
    {
        if (itemSO == null)
        {
            return;
        }
        sr.sprite = itemSO.icon;
        this.name = itemSO.itemName;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            anim.Play("pickup");
            OnLooted?.Invoke(itemSO, quantity);
            Destroy(gameObject,.5f);
        }
    }
}
