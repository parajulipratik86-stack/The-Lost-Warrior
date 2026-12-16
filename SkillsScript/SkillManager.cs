using UnityEngine;

public class SkillManager : MonoBehaviour
{
    public bool isbow = false;
    private void OnEnable()
    {
        SkillSlot.OnAbilityPointSpent += HandleAbilityPointsSpent;
    }
    private void OnDisable()
    {
        SkillSlot.OnAbilityPointSpent -= HandleAbilityPointsSpent;
    }
    public void HandleAbilityPointsSpent(SkillSlot slot)
    {
        string skillname = slot.skillso.skillname;
        switch (skillname)
        {
            case "Broken Heart":
                StatsSystem.Instance.UpdateMaxHealth(1);
                break;
            case "ToxicHeart":
                StatsSystem.Instance.damage += 1;
                break;
            default:
                Debug.LogWarning("Unknown Name: " + skillname);
                break;
        }
    }
}
