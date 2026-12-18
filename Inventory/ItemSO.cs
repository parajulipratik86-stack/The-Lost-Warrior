using UnityEngine;
[CreateAssetMenu(fileName ="New Item")]
public class ItemSo : ScriptableObject
{
    public string itemName;
    [TextArea]public string description;
    public Sprite icon;

    public bool isGold;
    public int stackSize = 10;
    [Header("Stats")]
    public int currenthealth;
    public int maxhealth;
    public int speed;
    public int damage;

    [Header("Temp Items")]
    public float duration;

  
}
