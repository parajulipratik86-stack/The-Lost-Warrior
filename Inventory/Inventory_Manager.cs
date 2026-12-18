using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

using static UnityEditor.Timeline.Actions.MenuPriority;

public class Inventory_Manager : MonoBehaviour
{
    public int gold;
    public TMP_Text goldtext;
    public InventorySlot[] itemslots;
    public USEITEM useItem;
    public GameObject lootprefab;
    public Transform player;
    

    private void Start()
    {
       
        foreach (var slot in itemslots)
        {
            slot.UpdateUI();
        }
    }

    private void OnEnable()
    {
        Loot.OnLooted += AddItem;
    }
    private void OnDisable()
    {
        Loot.OnLooted -= AddItem;
    }

    public void AddItem(ItemSo itemSO, int quantity)
    {
        if (itemSO.isGold)
        {
            gold += quantity;
            goldtext.text = gold.ToString();
            return;
        }

        foreach (var slot in itemslots)
        {
            if (slot.itemSO == itemSO && slot.quantity < itemSO.stackSize)
            {
                int availablespace = itemSO.stackSize - slot.quantity;
                int amountToAdd = Mathf.Min(availablespace, quantity);
                slot.quantity += amountToAdd;
                quantity -= amountToAdd;
                slot.UpdateUI();
                if (quantity <= 0)
                    return;
            }
        }

        foreach (var slot in itemslots)
            {
                if (slot.itemSO == null)
                {
                int amountToAdd = Mathf.Min(itemSO.stackSize ,quantity);
                    slot.itemSO = itemSO;
                    slot.quantity = quantity;
                    slot.UpdateUI();
                    return;
                }
                
            }
        if (quantity > 0)
        {
            DropLoot(itemSO, quantity);
        }
            
        

    }

    public void DropLoot(ItemSo itemSO,int quantity)
    {
        Loot loot= Instantiate(lootprefab, player.position, Quaternion.identity).GetComponent<Loot>();
        loot.Initz(itemSO,quantity);

    }

    public void UseItem(InventorySlot slot)
    {
        if(slot.itemSO!=null && slot.quantity >= 0)
        {
            useItem.ApplyItemEffects(slot.itemSO);
            slot.quantity--;
            if (slot.quantity <= 0)
            {
                slot.itemSO = null;
            }
            slot.UpdateUI();
        }
    }

    public void DropItem(InventorySlot slot)
    {
        DropLoot(slot.itemSO, 1);
        slot.quantity--;
        if (slot.quantity <= 0)
        {
            slot.itemSO = null;
        }
        slot.UpdateUI();
    }

    
}
