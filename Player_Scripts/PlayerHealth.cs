using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    
    public TMP_Text healthtext;
    public Animator healthanim;
    private void Start()
    {
        healthtext.text= "HP:" + StatsSystem.Instance.currenthealth+ "/" + StatsSystem.Instance.maxhealth;
    }
    public void ChangeHealth(int amount)
    {
        StatsSystem.Instance.currenthealth += amount;
        healthanim.Play("TextUpdate");
        healthtext.text = "HP:" + StatsSystem.Instance.currenthealth + "/" + StatsSystem.Instance.maxhealth;

        if (StatsSystem.Instance.currenthealth <= 0)
        {

            gameObject.SetActive(false);
        }
    }
}
