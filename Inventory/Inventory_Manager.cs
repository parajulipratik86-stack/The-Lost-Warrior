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
        else
        {
            foreach (var slot in itemslots)
            {
                if (slot.itemSO == null)
                {
                    slot.itemSO = itemSO;
                    slot.quantity = quantity;
                    slot.UpdateUI();
                    return;
                }
                
            }
            
        }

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

    
}
