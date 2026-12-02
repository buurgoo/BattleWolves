public class Wait : Skill
{
    public override int skillId { get { return 0; } }
    public override SkillType skillType { get { return SkillType.Conniving; } }
    public override SkillCategory category { get { return SkillCategory.Buff; } }

    public override void Cast(BattleWolf caster, BattleWolf oponent) { }
}