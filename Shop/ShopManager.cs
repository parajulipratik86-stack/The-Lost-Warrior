using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using System;

public class ShopManager : MonoBehaviour
{
    public static event Action<ShopManager, bool> OnShopStateChanged;
   [SerializeField] private List<ShopItems> shopItems;
   [SerializeField] private ShopSlot[] slots;
   [SerializeField] private Inventory_Manager inven;

    private void Start()
    {
        ArrangeShopItems();
        OnShopStateChanged?.Invoke(this, true);
    }

    public void ArrangeShopItems()
    {
        for (int i = 0; i < shopItems.Count && i<slots.Length; i++)
        {
            ShopItems items = shopItems[i];
            slots[i].Initialize(items.itemSO, items.price);
            slots[i].gameObject.SetActive(true);
        }
        for (int i = shopItems.Count; i < slots.Length; i++)
        {
            slots[i].gameObject.SetActive(false);   
        }
    }

    public void TryBuyItem(ItemSo itemSO,int price)
    {
        if (itemSO != null && inven.gold>=price)
        {
            if (HasSpace(itemSO))
            {
                inven.gold -= price;
                inven.goldtext.text = inven.gold.ToString();
                inven.AddItem(itemSO, 1);
            }
        }
    }
    private bool HasSpace(ItemSo itemSO)
    {
        foreach (var slot in inven.itemslots)
        {
            if(slot.itemSO== itemSO && slot.quantity < itemSO.stackSize)
            {
                return true;
            }
            else if(slot.itemSO== null)
            {
                return true;
            }
        }
            return false;
    }

    public void Sell(ItemSo itemSO)
    {
        if (itemSO == null)
            return;
        foreach (var slot in slots)
        {
            if(slot.itemSO== itemSO)
            {
                inven.gold += slot.price;
                inven.goldtext.text = inven.gold.ToString();
                return;
            }
            
        }
    }
}
[System.Serializable]
public class ShopItems
{
    public ItemSo itemSO;
    public int price;
}