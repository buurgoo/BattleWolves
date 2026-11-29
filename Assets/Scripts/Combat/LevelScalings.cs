using System.Collections.Generic;

public static class LevelScalings
{
    public static Dictionary<int, LevelScaling> levelScalings = new Dictionary<int, LevelScaling>()
    {
        {
            1,
            new LevelScaling(10, 10, 50, 10)
        },
        {
            2,
            new LevelScaling(15, 15, 70, 20)
        },
        {
            3,
            new LevelScaling(20, 20, 100, 50)
        },
        {
            4,
            new LevelScaling(30, 30, 150, 75)
        },
        {
            5,
            new LevelScaling(50, 50, 275, 150)
        },
        {
            6,
            new LevelScaling(60, 60, 400, 300)
        },
        {
            7,
            new LevelScaling(70, 70, 500, 500)
        },
        {
            8,
            new LevelScaling(80, 80, 650, 750)
        },
        {
            9,
            new LevelScaling(90, 90, 800, 1000)
        },
        {
            10,
            new LevelScaling(100, 100, 1000, -1)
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