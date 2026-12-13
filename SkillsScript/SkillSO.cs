using UnityEngine;


[CreateAssetMenu(fileName ="NewSkill",menuName= "SkillTree/Skill")]
public class SkillSO : ScriptableObject
{
    public string skillname;
    public int maxlevel;
    public Sprite SkillIcon;
    
}
