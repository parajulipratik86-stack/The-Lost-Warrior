using UnityEngine;
using TMPro;
public class StatsSystem : MonoBehaviour
{
    public static StatsSystem Instance;
    public TMP_Text healthtext;

    [Header("Combat Stats")]
    public float knockbackforce = 5f;
    public float knockbacktime = .3f;
    public float stuntime = .3f;
    public float attckrange = 1f;
    public int damage = 1;

    [Header("Movement")]
    public float speed = 5f;
    public int facingdirection = 1;

    [Header("Health stats")]
    public int currenthealth;
    public int maxhealth;

    private void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    public void UpdateMaxHealth(int amount)
    {
        maxhealth += amount;
        healthtext.text ="HP: "+ currenthealth + "/" + maxhealth;
    }
    public void UpdateHealth(int amount)
    {
        currenthealth += amount;
        if (currenthealth >= maxhealth)
        {
            currenthealth = maxhealth;
        }
        healthtext.text = "HP: " + currenthealth + "/" + maxhealth;
    }
    public void UpdateSpeed(int amount)
    {
        speed+= amount;
        
    }
}
