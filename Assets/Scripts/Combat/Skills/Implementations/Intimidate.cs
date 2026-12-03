using UnityEngine;

public class Intimidate : Skill
{
    public override int skillId { get { return 7; } }
    public override SkillType skillType { get { return SkillType.Intimidating; } }
    public override SkillCategory category { get { return SkillCategory.Debuff; } }

    public static int atkDebuff = 50;
    public static int defDonus = 50;

    public override void Cast(BattleWolf caster, BattleWolf oponent)
    {
        oponent.ModifyAtk((float)-atkDebuff / (float)100);
        oponent.ModifyDef((float)defDonus / (float)100);
    }
}