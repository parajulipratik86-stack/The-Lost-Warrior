using UnityEngine;
using TMPro;

public class StatsUI : MonoBehaviour
{
    public GameObject[] statslot;
    public CanvasGroup statsCanvas;
    private bool StatsOpen = false;
    public Panel pan;

    private void Start()
    {
        UpdateAllStats();
    }


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1)&& pan.panel.alpha==0)
        {
            UpdateAllStats();
            if (StatsOpen)
            {
                Time.timeScale = 1;
                statsCanvas.alpha = 0;
                UpdateAllStats();
                statsCanvas.blocksRaycasts = false;
                StatsOpen = false;
            }
            else
            {
                Time.timeScale = 0;
                statsCanvas.alpha = 1;
                UpdateAllStats();
                statsCanvas.blocksRaycasts = true;
                StatsOpen = true;
            }
            

        }
    }

    private void UpdateDamage()
    {
        statslot[0].GetComponentInChildren<TMP_Text>().text = "Damage: " + StatsSystem.Instance.damage;
    }

    private void UpdateSpeed()
    {
        statslot[1].GetComponentInChildren<TMP_Text>().text = "speed: " + StatsSystem.Instance.speed;
    }

    public void UpdateAllStats()
    {
        UpdateDamage();
        UpdateSpeed();
    }
}
