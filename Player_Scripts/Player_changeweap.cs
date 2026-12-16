using UnityEngine;

public class Player_changeweap : MonoBehaviour
{
    public Player_Combact combat;
    public Player_Bow bow;

    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            combat.enabled = !combat.enabled;
            bow.enabled = !bow.enabled;
        }
        
    }
}
