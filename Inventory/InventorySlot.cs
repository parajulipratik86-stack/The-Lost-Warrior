using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class InventorySlot : MonoBehaviour,IPointerClickHandler
{
    public ItemSo itemSO;
    public int quantity;
    public Image icon;
    public TMP_Text quantitytext;
    private Inventory_Manager inven;
    public static ShopManager shopActive;

    private void Start()
    {
        inven = GetComponentInParent<Inventory_Manager>();
        if (inven == null)
        {
            Debug.Log("Null");
        }
    }

    private void OnEnable()
    {
        ShopManager.OnShopStateChanged += HandleShop;
    }

    private void OnDisable()
    {
        ShopManager.OnShopStateChanged -= HandleShop;
    }

    public void HandleShop(ShopManager shopman, bool isOpen)
    {
        shopActive = isOpen ? shopman : null;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (quantity > 0)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                if (shopActive != null)
                {
                    shopActive.Sell(itemSO);
                    quantity--;
                    UpdateUI();
                }
                else
                {
                    if (itemSO.currenthealth > 0 && StatsSystem.Instance.currenthealth >= StatsSystem.Instance.maxhealth)
                        return;
                    inven.UseItem(this);
                }
            }

            else if (eventData.button == PointerEventData.InputButton.Right)
            {
                inven.DropItem(this);
            }


                if (inven == null)
            {
                Debug.Log("Null");
            }
        } 
    }

    public void UpdateUI()
    {
        if (quantity<=0)
        {
            itemSO = null;
        }
        if (itemSO != null)
        {
            icon.sprite = itemSO.icon;
            icon.gameObject.SetActive(true);
            quantitytext.text = quantity.ToString();
        }

        else
        {
            icon.gameObject.SetActive(false);
            quantitytext.text = "";
        }
    }

}
