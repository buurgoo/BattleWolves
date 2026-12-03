using System;
using System.Collections.Generic;

public static class FridgeInventory
{
    private static Dictionary<HuntingGroundsItems, int> items => WolfSessionData.FridgeItems;

    public static void Add(HuntingGroundsItems food)
    {
        if (!items.ContainsKey(food)) items[food] = 0;
        items[food]++;
        WolfSessionData.SaveAll();
    }

    public static int GetCount(HuntingGroundsItems food)
    {
        return items.GetValueOrDefault(food, 0);
    }

    public static bool Remove(HuntingGroundsItems food)
    {
        if (GetCount(food) <= 0) return false;

        items[food]--;
        WolfSessionData.SaveAll();
        return true;
    }
}