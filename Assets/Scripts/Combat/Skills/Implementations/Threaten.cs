using UnityEngine;

public class Threaten : Skill
{
    public override int skillId { get { return 11; } }
    public override SkillType skillType { get { return SkillType.Aggressive; } }
    public override SkillCategory category { get { return SkillCategory.Damage; } }

    public static int motionValue = 10;

    public override void Cast(BattleWolf caster, BattleWolf oponent)
    {
        oponent.TakeSkillDamage(caster.CalculateAtkSkillDamage((float)motionValue / (float)100));
    }
}