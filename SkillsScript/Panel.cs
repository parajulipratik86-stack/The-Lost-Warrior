using UnityEngine;

public class Panel : MonoBehaviour
{
    public CanvasGroup panel;
    private bool open = false;
    public StatsUI stat;

    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha2)&& stat.statsCanvas.alpha==0)
        {
            if (open)
            {
                Time.timeScale = 1;
                panel.alpha = 0;
                panel.blocksRaycasts = false;
                open = false;
            }
            else
            {
                Time.timeScale = 0;
                panel.alpha = 1;
                panel.blocksRaycasts = true;
                open = true;
            }
        }
    }
}
