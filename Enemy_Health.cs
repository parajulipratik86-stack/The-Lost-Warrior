using UnityEngine;

public class Enemy_Health : MonoBehaviour
{
    public int currenthealth;
    public int maxhealth;
    void Start()
    {
        currenthealth = maxhealth;
    }

    public void ChangeHealth(int damage)
    {
        
        if (currenthealth> maxhealth)
        {
            currenthealth = maxhealth;
        }
        else if (currenthealth <= maxhealth)
        {
            currenthealth += damage;
        }
        if (currenthealth <= 0)
        {
            Destroy(gameObject);
        }

    }
}
