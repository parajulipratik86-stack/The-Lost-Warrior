using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using NUnit.Framework;
using System.Collections.Generic;

public class SkillSlot : MonoBehaviour
{
    public SkillSO skillso;
    public Image skillIcon;
    public int currentlevel;
    public bool isUnLocked;
    public Button skillbutton;
    public List<SkillSlot> prereq;

    public TMP_Text LevelText;
    public static event Action<SkillSlot> OnAbilityPointSpent;
    public static event Action<SkillSlot> OnSkillsUnlocked;



    private void OnValidate()
    {
        if(skillso!= null && LevelText!=null)
        {
            UpdateUI();
        }
    }

    private void UpdateUI()
    {
        skillIcon.sprite = skillso.SkillIcon;
        if (isUnLocked)
        {
            skillbutton.interactable = true;
            LevelText.text = currentlevel.ToString() + "/" + skillso.maxlevel.ToString();
            skillIcon.color = Color.white;
        }
        else
        {
            skillbutton.interactable = false;
            LevelText.text = "Locked";
            skillIcon.color = Color.grey;
        }
    }

    public void Unlock()
    {
        isUnLocked = true;
        UpdateUI();
    }

    public void TryUpgradeSkill()
    {
        if(isUnLocked && currentlevel< skillso.maxlevel)
        {
            currentlevel++;
            OnAbilityPointSpent?.Invoke(this);
            if (currentlevel >= skillso.maxlevel) 
            {
                OnSkillsUnlocked?.Invoke(this);
            }
            UpdateUI();
        }
    }

    public bool CanUnlockSkill()
    {
        foreach (SkillSlot slot in prereq)
        {
            if(!slot.isUnLocked || slot.currentlevel< slot.skillso.maxlevel)
            {
                return false;
            }
        }
        return true;
    }
}
