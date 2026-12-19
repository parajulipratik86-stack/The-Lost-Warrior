using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopSlot : MonoBehaviour
{
    public ItemSo itemSO;
    public TMP_Text itemNameText;
    public TMP_Text priceText;
    public Image itemImage;


    [SerializeField] private ShopManager shopman;

    public int price;

    public void Initialize(ItemSo newSO, int price)
    {
        itemSO = newSO;
        itemImage.sprite = itemSO.icon;
        itemNameText.text = itemSO.itemName;
        this.price = price;
        priceText.text = price.ToString()+"$";

    }

   

    public void Buy()
    {
        shopman.TryBuyItem(itemSO, price);
    }
    
}
