using UnityEngine;
using System.Collections.Generic;

namespace System
{
    public static class WolfSessionData
    {
        private const string PrefPrefix = "WolfSessionData.";

        [UnityEngine.RuntimeInitializeOnLoadMethod(UnityEngine.RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Initialize() => Load();

        public static readonly Dictionary<HuntingGroundsItems, int> FridgeItems = new();
        public static bool[] beatLevels = new bool[15];

        public static int level = 1;
        public static int Money = 10000; // Temp value for debug
        
        public static float hp = 100f;
        
        public static int currentXP = 0;

        public static Type skill1 = typeof(Bite);
        public static Type skill2 = typeof(GoForThroat);
        public static Type skill3 = typeof(Rage);
        public static Type skill4 = typeof(FinishOff);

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
            SaveAll();
        }
        
        public static void SaveAll()
        {
            PlayerPrefs.SetInt(PrefPrefix + "level", level);
            PlayerPrefs.SetInt(PrefPrefix + "currentXP", currentXP);
            PlayerPrefs.SetInt(PrefPrefix + "money", Money);

            PlayerPrefs.SetFloat(PrefPrefix + "hp", hp);
            PlayerPrefs.SetFloat(PrefPrefix + "sleepy", sleepy);
            PlayerPrefs.SetFloat(PrefPrefix + "hungry", hungry);
            PlayerPrefs.SetFloat(PrefPrefix + "stinky", stinky);
            PlayerPrefs.SetFloat(PrefPrefix + "bloodthirst", bloodthirst);

            for (int i = 0; i < beatLevels.Length; i++)
                PlayerPrefs.SetInt(PrefPrefix + "beatLevel." + i, beatLevels[i] ? 1 : 0);

            foreach (var item in FridgeItems)
                PlayerPrefs.SetInt(PrefPrefix + "fridge." + (int)item.Key, item.Value);

            PlayerPrefs.SetString(PrefPrefix + "skill1", skill1.AssemblyQualifiedName);
            PlayerPrefs.SetString(PrefPrefix + "skill2", skill2.AssemblyQualifiedName);
            PlayerPrefs.SetString(PrefPrefix + "skill3", skill3.AssemblyQualifiedName);
            PlayerPrefs.SetString(PrefPrefix + "skill4", skill4.AssemblyQualifiedName);
            PlayerPrefs.Save();
        }

        public static void Load()
        {
            level = PlayerPrefs.GetInt(PrefPrefix + "level", level);
            currentXP = PlayerPrefs.GetInt(PrefPrefix + "currentXP", currentXP);
            Money = PlayerPrefs.GetInt(PrefPrefix + "money", Money);

            hp = Mathf.Clamp(PlayerPrefs.GetFloat(PrefPrefix + "hp", hp), 0f, 100f);
            sleepy = Mathf.Clamp(PlayerPrefs.GetFloat(PrefPrefix + "sleepy", sleepy), 0f, 100f);
            hungry = Mathf.Clamp(PlayerPrefs.GetFloat(PrefPrefix + "hungry", hungry), 0f, 100f);
            stinky = Mathf.Clamp(PlayerPrefs.GetFloat(PrefPrefix + "stinky", stinky), 0f, 100f);
            bloodthirst = Mathf.Clamp(PlayerPrefs.GetFloat(PrefPrefix + "bloodthirst", bloodthirst), 0f, 100f);

            for (int i = 0; i < beatLevels.Length; i++)
                beatLevels[i] = PlayerPrefs.GetInt(PrefPrefix + "beatLevel." + i, 0) == 1;

            foreach (HuntingGroundsItems item in global::System.Enum.GetValues(typeof(HuntingGroundsItems)))
                FridgeItems[item] = PlayerPrefs.GetInt(PrefPrefix + "fridge." + (int)item, 0);

            skill1 = LoadSkill(PrefPrefix + "skill1", skill1);
            skill2 = LoadSkill(PrefPrefix + "skill2", skill2);
            skill3 = LoadSkill(PrefPrefix + "skill3", skill3);
            skill4 = LoadSkill(PrefPrefix + "skill4", skill4);
        }

        private static global::System.Type LoadSkill(string key, global::System.Type fallback)
        {
            string assemblyQualifiedName = PlayerPrefs.GetString(key, string.Empty);
            return !string.IsNullOrEmpty(assemblyQualifiedName)
                ? global::System.Type.GetType(assemblyQualifiedName) ?? fallback
                : fallback;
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

            SaveAll();
        }

        public static void BeatLevel(int level)
        {
            beatLevels[level - 1] = true;
            SaveAll();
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
            SaveAll();
        }

        public static void SaveHPFromBattle(int currentBattleHP, int maxBattleHP)
        {
            if (maxBattleHP <= 0)
            {
                hp = 0f;
                SaveAll();
                return;
            }

            float percent = ((float)currentBattleHP / maxBattleHP) * 100f;
            hp = Mathf.Clamp(percent, 0f, 100f);
            SaveAll();
        }
    }
}
