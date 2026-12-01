using System;
using System.Linq;
using UnityEngine;

public class AutoBattleWolfRandom : AutoBattleWolf
{
    private System.Type[] skills = new System.Type[4];
    public int randomSeed;

    public override void InitBaseStats()
    {
        base.InitBaseStats();
        UnityEngine.Random.InitState(randomSeed);

        int i = 0;
        int[] skillIds = new int[4];
        while (true)
        {
            if (i == 4) { break; }
            int skillId = UnityEngine.Random.Range(1, 13);
            if (skillId == 10 || skillIds.Contains(skillId)) { continue; }
            skillIds[i] = skillId;
            i++;
        }
        for (int k = 0; k < 4; k++)
        {
            skills[k] = SkillTypes.skillTypes[skillIds[k]];
        }
    }

    protected override void SetType()
    {
        for (int i = 0; i < 4; i++)
        {
            Skill skill1 = (Skill)Activator.CreateInstance(skills[i]);
            for (int j = i + 1; j < 4; j++)
            {
                Skill skill2 = (Skill)Activator.CreateInstance(skills[j]);
                if (skill1.skillType == skill2.skillType)
                {
                    type = skill1.skillType;
                    return;
                }
            }
        }
        Skill skill = (Skill)Activator.CreateInstance(skills[0]);
        type = skill.skillType;
    }

    public override void SelectSkill()
    {
        System.Type skillType = skills[UnityEngine.Random.Range(0, 3)];
        selectedSkill = (Skill)Activator.CreateInstance(skillType);
        battleManager.PlayerSelectedSkill(this);
    }
}