using System.Collections.Generic;

public static class BattlesInfo
{
    public static Dictionary<int, BattleInfo> battles = new Dictionary<int, BattleInfo>()
    {
        {
            1,
            new BattleInfo(101, 1, typeof(AutoBattleWolfRandom), 20, 5)
        },{
            2,
            new BattleInfo(102, 2, typeof(AutoBattleWolfRandom), 30, 10)
        },{
            3,
            new BattleInfo(103, 3, typeof(AutoBattleWolfRandom), 40, 15)
        },{
            4,
            new BattleInfo(104, 4, typeof(AutoBattleWolfRandom), 20, 20)
        },{
            5,
            new BattleInfo(105, 4, typeof(AutoBattleWolfConniving), 30, 25)
        },{
            6,
            new BattleInfo(106, 5, typeof(AutoBattleWolfRandom), 25, 30)
        },{
            7,
            new BattleInfo(107, 5, typeof(AutoBattleWolfAggressive), 35, 35)
        },{
            8,
            new BattleInfo(108, 6, typeof(AutoBattleWolfRandom), 30, 40)
        },{
            9,
            new BattleInfo(109, 6, typeof(AutoBattleWolfIntimidating), 40, 45)
        },{
            10,
            new BattleInfo(110, 7, typeof(AutoBattleWolfRandom), 80, 50)
        },{
            11,
            new BattleInfo(111, 8, typeof(AutoBattleWolfRandom), 90, 55)
        },{
            12,
            new BattleInfo(112, 9, typeof(AutoBattleWolfRandom), 100, 60)
        },{
            13,
            new BattleInfo(113, 10, typeof(AutoBattleWolfAggressive), 300, 75)
        },{
            14,
            new BattleInfo(114, 10, typeof(AutoBattleWolfConniving), 300, 75)
        },{
            15,
            new BattleInfo(115, 10, typeof(AutoBattleWolfIntimidating), 300, 75)
        },
    };
}

public class BattleInfo
{
    public int Id;
    public int level;
    public System.Type oponent;

    public int XP;
    public int money;

    public BattleInfo(int id, int level, System.Type oponent, int xp, int money)
    {
        Id = id;
        this.level = level;
        this.oponent = oponent;
        XP = xp;
        this.money = money;
    }
}