using System.Collections.Generic;

public static class BattlesInfo
{
    public static Dictionary<int, BattleInfo> battles = new Dictionary<int, BattleInfo>()
    {
        {
            1,
            new BattleInfo(1, typeof(AutoBattleWolfAggressive), 10, 5)
        },
        
    };
}

public class BattleInfo
{
    public int level;
    public System.Type oponent;

    public int XP;
    public int money;

    public BattleInfo(int level, System.Type oponent, int xp, int money)
    {
        this.level = level;
        this.oponent = oponent;
        XP = xp;
        this.money = money;
    }
}