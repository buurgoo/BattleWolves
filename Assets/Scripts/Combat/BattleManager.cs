using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    [SerializeField] public BattleWolf player1;
    [SerializeField] public BattleWolf player2;

    [SerializeField] private GameObject player1shadow;
    [SerializeField] private GameObject player2shadow;

    [SerializeField] private CombatUI ui;

    [Header("Match Rewards")]
    private int level;
    private int winXPReward;
    private int winMoneyReward;

    private bool _currentTurn = false;
    private bool _isCombatOver = false;

    public void Start()
    {   
        player1.Init();
        //player2.Init();
    }

    public void StartCombat(int level) 
    {
        this.level = level;

        AutoBattleWolf player2 = gameObject.AddComponent(BattlesInfo.battles[level].oponent) as AutoBattleWolf;
        if (player2 is AutoBattleWolfRandom)
        {
            AutoBattleWolfRandom player2rand = (AutoBattleWolfRandom)player2;
            player2rand.randomSeed = BattlesInfo.battles[level].Id;
            player2 = player2rand;
        }
        player2.battleManager = this;
        player2.playerId = true;
        player2.level = BattlesInfo.battles[level].level;
        player2.ui = ui;
        this.player2 = player2;

        player2.Init();

        ui.SetAnimator(true, player2.type.ToString());

        winXPReward = BattlesInfo.battles[level].XP;
        winMoneyReward = BattlesInfo.battles[level].money;

        ui.displayHP.Invoke(player1.CurrentHP(), player1.MaxHP(), false);
        ui.displayHP.Invoke(player2.CurrentHP(), player2.MaxHP(), true);

        TurnStart(); 
    }

    private void SwitchTurn()
    {
        if (_currentTurn) { _currentTurn = false; }
        else _currentTurn = true;
    }

    private void LightUp(bool player)
    {
        if (!player) { player1shadow.GetComponent<SpriteRenderer>().color = Color.white; }
        else { player2shadow.GetComponent<SpriteRenderer>().color = Color.white; }
    }

    private void Dim(bool player)
    {
        if (!player) { player1shadow.GetComponent<SpriteRenderer>().color = Color.black; }
        else { player2shadow.GetComponent<SpriteRenderer>().color = Color.black; }
    }

    private BattleWolf GetPlayer()
    {
        if (_currentTurn) return player2;
        else return player1;
    }

    private BattleWolf GetOponent()
    {
        if (_currentTurn) return player1;
        else return player2;
    }

    private void LingeringSkillsTick(BattleWolf player)
    {
        for (int i = 0; i < player.lingeringSkills.Length; i++)
        {
            if (player.lingeringSkills[i] != null)
            {
                if (player.lingeringSkills[i].isActive)
                {
                    StartCoroutine(DelayTick(player, i));
                }
                else { player.lingeringSkills[i] = null; }
            }
        }
    }

    private IEnumerator DelayTick(BattleWolf player, int i)
    {
        yield return new WaitForSeconds(1f);
        player.lingeringSkills[i].Tick(player);
        ui.displayHP.Invoke(player.CurrentHP(), player.MaxHP(), _currentTurn);
    }

    private void TurnStart()
    {
        if (_isCombatOver) return;
        
        BattleWolf player = GetPlayer();
        Debug.Log($"Waiting for '{_currentTurn}' player.");

        LingeringSkillsTick(player);
        if (CheckCombatEnd()) return;
        ui.displayEffects.Invoke(player.lingeringSkills, _currentTurn);

        if (player.selectedSkill != null) 
        { 
            player.selectedSkill.Cast(player, GetOponent());
            player.RecordUsedSkill(player.selectedSkill);
            ui.displayAttack.Invoke(player.selectedSkill, _currentTurn);
            player.selectedSkill = null;
            
            if (CheckCombatEnd()) return;
        }
        StartCoroutine(PlayOutSkill(player));
    }

    private IEnumerator PlayOutSkill(BattleWolf player)
    {
        yield return new WaitForSeconds(1f);
        LightUp(_currentTurn);
        player.SelectSkill();
    }


    public void PlayerSelectedSkill(BattleWolf player)
    {
        if (_isCombatOver) return;
        
        if (player == GetPlayer())
        {
            TurnContinue();
        }
    }

    private void TurnContinue()
    {
        BattleWolf player = GetPlayer();
        player.selectedSkill.Cast(player, GetOponent());
        player.RecordUsedSkill(player.selectedSkill);
        ui.displayAttack.Invoke(player.selectedSkill, _currentTurn);
        Debug.Log($"'{_currentTurn}' player finished turn.");
        Dim(_currentTurn);

        player.selectedSkill = null;

        if (CheckCombatEnd()) return;

        SwitchTurn();
        TurnStart();
    }

    private bool CheckCombatEnd()
    {
        if (player1.CurrentHP() <= 0 || player2.CurrentHP() <= 0)
        {
            _isCombatOver = true;
            bool player2Won = player1.CurrentHP() <= 0;
            if (player2Won) { Dim(false); }
            else { Dim(true); }
            BattleWolf winner = player2Won ? player2 : player1;

            int awardedXP = 0;
            int awardedMoney = 0;

            if (!player2Won)
            {
                if (!WolfSessionData.beatLevels[level]) { awardedXP = winXPReward; }
                else { awardedMoney += level * 3; }
                awardedMoney += winMoneyReward;
                System.WolfSessionData.AddRewards(awardedXP, awardedMoney);
                WolfSessionData.BeatLevel(level);
            }
            WolfSessionData.SaveHPFromBattle(player1.CurrentHP(), player1.MaxHP());

            StartCoroutine(DelayPopUp(player2Won, player1.CurrentHP(), winner.MaxHP(), awardedXP, awardedMoney));

            return true;
        }

        return false;
    }

    private IEnumerator DelayPopUp(bool player2Won, int hp, int maxhp, int xp, int money)
    {
        yield return new WaitForSeconds(2.5f);
        ui.ShowEndCombatPopup(
            winnerName: player2Won ? "Player 2" : "Player 1",
            remainingHP: hp,
            maxHP: maxhp,
            xpReward: xp,
            moneyReward: money
        );
    }
}
