using UnityEngine;

public class BodySlam : Skill
{
    public override int skillId { get { return 4; } }
    public override SkillType skillType { get { return SkillType.Intimidating; } }
    public override SkillCategory category { get { return SkillCategory.Damage; } }

    public static int damage = 20;

    public override void Cast(BattleWolf caster, BattleWolf oponent)
    {
        oponent.TakeSkillDamage(caster.CalculateCurrentHPSkillDamage((float)damage / (float)100));
    }
}