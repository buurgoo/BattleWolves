using UnityEngine;

public class Tackle : Skill
{
    public override int skillId { get { return 13; } }
    public override SkillType skillType { get { return SkillType.Intimidating; } }
    public override SkillCategory category { get { return SkillCategory.Damage; } }

    public static int motionValue = 10;

    public override void Cast(BattleWolf caster, BattleWolf oponent)
    {
        oponent.TakeSkillDamage(caster.CalculateMaxHPSkillDamage((float)motionValue / (float)100));
    }
}