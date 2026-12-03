using TMPro;
using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public int currenthealth;
    public int maxhealth;
    public TMP_Text healthtext;
    public Animator healthanim;
    private void Start()
    {
        healthtext.text= "HP:" + currenthealth+ "/" + maxhealth;
    }
    public void ChangeHealth(int amount)
    {
        currenthealth += amount;
        healthanim.Play("TextUpdate");
        healthtext.text = "HP:" + currenthealth + "/" + maxhealth;

        if (currenthealth <= 0)
        {

            gameObject.SetActive(false);
        }
    }
}
