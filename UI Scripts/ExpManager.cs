using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class ExpManager : MonoBehaviour
{
    public int level;
    public int exptolevel = 10;
    public int currentexp;
    private float expmult = 1.5f;
    public Slider expslider;
    public TMP_Text leveltext;

    public static event Action<int> OnLevelUp;


    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.KeypadEnter))
        {
            GainEXP(2);
        }
        
    }

    private void OnEnable()
    {
        Enemy_Health.OnMonsterDefeated += GainEXP;
    }

    private void OnDisable()
    {
        Enemy_Health.OnMonsterDefeated -= GainEXP;
    }

    public void GainEXP(int amount)
    {
        currentexp += amount;
        if(currentexp>= exptolevel)
        {
            LevelUp();
        }
        UpdateExp();
    }
    private void LevelUp()
    {

        level++;
        currentexp -= exptolevel;
        exptolevel = Mathf.RoundToInt(exptolevel * expmult);
        OnLevelUp?.Invoke(1);
    }
    public void UpdateExp()
    {
        expslider.maxValue = exptolevel;
        expslider.value = currentexp;
        leveltext.text = "Level: " + level;
    }
}
