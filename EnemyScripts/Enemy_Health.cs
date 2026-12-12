using System;
using UnityEngine;

public class Enemy_Health : MonoBehaviour
{
    public int currenthealth;
    public int maxhealth;
    public int expreward=3;
    public delegate void MonsterDefeated(int exp);
    public static event MonsterDefeated OnMonsterDefeated;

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
            OnMonsterDefeated(expreward);
            Destroy(gameObject);
        }

    }
}
