using System;
using System.Collections;
using UnityEngine;

public abstract class AutoBattleWolf : BattleWolfUI
{
    public int level = WolfSessionData.level;

    public override PlayerStats playerStats
    {
        get
        {
            return new PlayerStats(level);
        }
    }

    public override void InitBaseStats()
    {
        _baseAtk = LevelScalings.levelScalings[playerStats.level].Atk;
        _baseDef = LevelScalings.levelScalings[playerStats.level].Def;
        _baseHP = LevelScalings.levelScalings[playerStats.level].HP;
    }

    public override void SelectSkill()
    {
        StartCoroutine(DelayTurn());
    }

    private IEnumerator DelayTurn()
    {
        yield return new WaitForSeconds(1f);
        battleManager.PlayerSelectedSkill(this);
    }
}
