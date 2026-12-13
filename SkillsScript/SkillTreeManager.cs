using UnityEngine;
using TMPro;


public class SkillTreeManager : MonoBehaviour
{
    public SkillSlot[] Skillslots;
    public TMP_Text pointstext;
    public int availablePoints;

    private void Start()
    {
        foreach (SkillSlot slot in Skillslots)
        {
            slot.skillbutton.onClick.AddListener(()=>CheckAvailablePoints(slot));
            UpdateAvailablePoints(0);
        }
    }

    public void CheckAvailablePoints(SkillSlot slot)
    {
        if (availablePoints > 0)
        {
            slot.TryUpgradeSkill();
        }
    }

    private void OnEnable()
    {
        SkillSlot.OnAbilityPointSpent += HandleAbilityPointsSpent;
        SkillSlot.OnSkillsUnlocked += HandleSkillsUnlocked;
        ExpManager.OnLevelUp += UpdateAvailablePoints;
    }
    private void OnDisable()
    {
        SkillSlot.OnAbilityPointSpent -= HandleAbilityPointsSpent;
        SkillSlot.OnSkillsUnlocked -= HandleSkillsUnlocked;
        ExpManager.OnLevelUp -= UpdateAvailablePoints;

    }

    public void UpdateAvailablePoints(int amount)
    {
        availablePoints+=amount;
        pointstext.text = "Points: " + availablePoints.ToString();


    }

    public void HandleAbilityPointsSpent(SkillSlot skillSlot)
    {
        if (availablePoints > 0)
        {
            UpdateAvailablePoints(-1);
        }
    }

    public void HandleSkillsUnlocked(SkillSlot skillSlot)
    {
        foreach (SkillSlot slot in Skillslots)
        {
            if(!slot.isUnLocked && slot.CanUnlockSkill())
            {

            slot.Unlock();
            }
        }
    }
}
