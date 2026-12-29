using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ShopInfo : MonoBehaviour
{
    public CanvasGroup infopanel;
    public TMP_Text itemname;
    public TMP_Text descriptionText;

    public TMP_Text[] statsText;
    private RectTransform infopanelrect;
    private void Awake()
    {
        infopanelrect = GetComponent<RectTransform>(); 
    }
    public void ShowItemInfo(ItemSo itemSO)
    {
        infopanel.alpha = 1;
        itemname.text = itemSO.itemName;
        descriptionText.text = itemSO.description;
        List<string> stats = new List<string>();
        if (itemSO.currenthealth > 0) stats.Add("Health:" + itemSO.currenthealth.ToString());
        if (itemSO.damage > 0) stats.Add("Damage: " + itemSO.damage.ToString());
        if (itemSO.speed > 0) stats.Add("Speed: " + itemSO.speed.ToString());
        if (itemSO.duration > 0) stats.Add("Duration: " + itemSO.duration.ToString());
        if (stats.Count <= 0)
            return;
        for (int i = 0; i < statsText.Length; i++)
        {
            if (i<stats.Count)
            {
                statsText[i].text = stats[i];
                statsText[i].gameObject.SetActive(true);
            }
            else
            {
                statsText[i].gameObject.SetActive(false);
            } 
        } 
    }
    public void HideItemInfo()
    {
        infopanel.alpha = 0;
        itemname.text = "";
        descriptionText.text = "";
    }
    public void FollowMouse()
    {
        Vector3 mousepos = Input.mousePosition;
        Vector3 offset = new Vector3(10, -10, 0);
        infopanelrect.position = mousepos + offset;
    }
}
