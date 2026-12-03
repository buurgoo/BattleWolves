using System.Collections.Generic;

public static class SkillsInventory
{
    private static readonly HashSet<SkillLevel> items = new();

    public static void Add(SkillLevel skill)
    {
        items.Add(skill);
    }

    public static int GetSkillLevel(SkillLevel skill)
    {
        return items.Contains(skill) ? 1 : 0;
    }

    public static bool HasSkill(SkillLevel skill)
    {
        return items.Contains(skill);
    }
}