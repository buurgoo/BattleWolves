using UnityEngine;

public class GoForThroat : Skill
{
    public override int skillId { get { return 8; } }
    public override SkillType skillType { get { return SkillType.Aggressive; } }
    public override SkillCategory category { get { return SkillCategory.Damage; } }

    public static int damage = 15;
    public static int HPDebuff = 10;

    public override void Cast(BattleWolf caster, BattleWolf oponent)
    {
        if (Random.Range(0f, 1f) > 0.1f)
        {
            oponent.TakeSkillDamage(caster.CalculateAtkSkillDamage((float)damage / (float)100));
            
            if ((caster.Def() * 2 < caster.Atk()) && (Random.Range(0f, 1f) > 0.7f))
            {
                oponent.ModifyHP((float)-HPDebuff / (float)100, false);
            }
        }
    }
}