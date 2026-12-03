using UnityEngine;
using System.Collections.Generic;

namespace System
{
    public static class WolfSessionData
    {
        public static readonly Dictionary<HuntingGroundsItems, int> FridgeItems = new();
        public static bool[] beatLevels = new bool[15];

        public static int level = 1;
        public static int Money = 10000; // Temp value for debug
        
        public static float hp = 100f;
        
        public static int currentXP = 0;

        public static Type skill1 = typeof(Wait);
        public static Type skill2 = typeof(Scratch);
        public static Type skill3 = typeof(LickWounds);
        public static Type skill4 = typeof(BodySlam);

        public static float sleepy = 0f;
        public static float hungry = 0f;
        public static float stinky = 0f;
        public static float bloodthirst = 0f;

        public static void SaveNeeds(float currentSleepy, float currentHungry, float currentStinky, float currentBloodthirst, float currentHP)
        {
            sleepy = Mathf.Clamp(currentSleepy, 0f, 100f);
            hungry = Mathf.Clamp(currentHungry, 0f, 100f);
            stinky = Mathf.Clamp(currentStinky, 0f, 100f);
            bloodthirst = Mathf.Clamp(currentBloodthirst, 0f, 100f);
            hp = Mathf.Clamp(currentHP, 0f, 100f);
        }
        
        public static void AddRewards(int xpGain, int moneyGain)
        {
            currentXP += xpGain;
            Money += moneyGain;
            int requiredXP = LevelScalings.levelScalings[level].XP;

            while (currentXP >= requiredXP && level < 10)
            {
                currentXP -= requiredXP;
                level++;
                requiredXP = LevelScalings.levelScalings[level].XP;
            }
        }

        public static void BeatLevel(int level)
        {
            beatLevels[level - 1] = true;
        }

        public static PlayerStats BuildBattleStats()
        {
            return PlayerStats.GetHomeStats(
                skill1, skill2, skill3, skill4,
                level, sleepy, hungry, stinky, bloodthirst, hp
            );
        }
        
        public static void SaveHP(float currentHPPercent)
        {
            hp = Mathf.Clamp(currentHPPercent, 0f, 100f);
        }

        public static void SaveHPFromBattle(int currentBattleHP, int maxBattleHP)
        {
            if (maxBattleHP <= 0)
            {
                hp = 0f;
                return;
            }

            float percent = ((float)currentBattleHP / maxBattleHP) * 100f;
            hp = Mathf.Clamp(percent, 0f, 100f);
        }
    }
}