using UnityEngine;

public class Buttons : MonoBehaviour
{
   public void OpenItems()
    {
        if (ShopKeeper.currenshopkeeper != null)
        {
            ShopKeeper.currenshopkeeper.OpenItemShop();
        }
    }
    public void OpenWeapons()
    {
        if (ShopKeeper.currenshopkeeper != null)
        {
            ShopKeeper.currenshopkeeper.OpenWeaponShop();
        }
    }
    public void OpenArmour()
    {
        if (ShopKeeper.currenshopkeeper != null)
        {
            ShopKeeper.currenshopkeeper.OpenArmourShop();
        }
    }
}
