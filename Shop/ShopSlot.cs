using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ShopSlot : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,IPointerMoveHandler
{
    public ItemSo itemSO;
    public TMP_Text itemNameText;
    public TMP_Text priceText;
    public Image itemImage;


    [SerializeField] private ShopManager shopman;
    [SerializeField] private ShopInfo shopinfo;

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

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (itemSO != null)
            shopinfo.ShowItemInfo(itemSO);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        shopinfo.HideItemInfo();
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (itemSO != null)
            shopinfo.FollowMouse();
    }
}
