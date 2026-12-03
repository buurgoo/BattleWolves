using UnityEngine;

public class Trip : Skill
{
    public override int skillId { get { return 12; } }
    public override SkillType skillType { get { return SkillType.Conniving; } }
    public override SkillCategory category { get { return SkillCategory.Damage; } }

    public static int motionValue = 10;

    public override void Cast(BattleWolf caster, BattleWolf oponent)
    {
        oponent.TakeSkillDamage(caster.CalculateDefSkillDamage((float)motionValue / (float)100));
    }
}