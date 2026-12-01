using System.Collections.Generic;

public static class LevelScalings
{
    public static Dictionary<int, LevelScaling> levelScalings = new Dictionary<int, LevelScaling>()
    {
        {
            1,
            new LevelScaling(10, 10, 10, 20)
        },
        {
            2,
            new LevelScaling(15, 15, 15, 30)
        },
        {
            3,
            new LevelScaling(20, 20, 20, 40)
        },
        {
            4,
            new LevelScaling(30, 30, 30, 50)
        },
        {
            5,
            new LevelScaling(50, 50, 50, 60)
        },
        {
            6,
            new LevelScaling(60, 60, 60, 70)
        },
        {
            7,
            new LevelScaling(70, 70, 70, 80)
        },
        {
            8,
            new LevelScaling(80, 80, 80, 90)
        },
        {
            9,
            new LevelScaling(90, 90, 90, 1000)
        },
        {
            10,
            new LevelScaling(100, 100, 100, -1)
        },
    };
}

public class LevelScaling
{
    public int Atk;
    public int Def;
    public int HP;

    public int XP;

    public LevelScaling(int atk, int def, int hp, int xp)
    {
        Atk = atk;
        Def = def;
        HP = hp;
        XP = xp;
    }
}