using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CombatUI : MonoBehaviour
{
    [SerializeField] private GameObject player1obj;
    [SerializeField] private GameObject player2obj;
    private Animator player1animator;
    private Animator player2animator;

    [SerializeField] private TextMeshProUGUI player1HP;
    [SerializeField] private TextMeshProUGUI player2HP;
    [SerializeField] private GameObject player1HPbar;
    [SerializeField] private GameObject player2HPbar;

    [SerializeField] private TextMeshProUGUI player1Damage;
    private Stack<string> player1DamageStack = new Stack<string>();
    private bool player1DamageDisplaying = false;
    [SerializeField] private TextMeshProUGUI player2Damage;
    private Stack<string> player2DamageStack = new Stack<string>();
    private bool player2DamageDisplaying = false;

    [SerializeField] private TextMeshProUGUI player1Attack;
    [SerializeField] private TextMeshProUGUI player2Attack;

    [SerializeField] private TextMeshProUGUI player1Effects;
    [SerializeField] private TextMeshProUGUI player2Effects;

    [SerializeField] private Button playerSkill1;
    [SerializeField] private Button playerSkill2;
    [SerializeField] private Button playerSkill3;
    [SerializeField] private Button playerSkill4;

    [Header("End Combat Popup")]
    [SerializeField] private GameObject endCombatPopup;
    [SerializeField] private TextMeshProUGUI winnerText;
    [SerializeField] private TextMeshProUGUI remainingHPText;
    //[SerializeField] private TextMeshProUGUI usedSkillsText;
    [SerializeField] private TextMeshProUGUI rewardsText;
    
    [SerializeField] private Button backToHomeButton;
    [SerializeField] private string homeSceneName = "Home";

    public UnityEvent<int, int, bool> displayHP;
    public UnityEvent<int, bool, bool> displayDamage;
    public UnityEvent<Skill, bool> displayAttack;
    public UnityEvent<LingeringSkill[], bool> displayEffects;

    public void Start()
    {
        displayHP.AddListener(DisplayHP);
        displayDamage.AddListener(DisplayDamage);
        displayAttack.AddListener(DisplayAttack);
        displayEffects.AddListener(DisplayEffects);

        backToHomeButton.onClick.AddListener(ReturnToHome);
        endCombatPopup.SetActive(false);

        player1animator = player1obj.GetComponent<Animator>();
        player2animator = player2obj.GetComponent<Animator>();
    }

    public void Update()
    {
        if (player1DamageStack.Count != 0 && !player1DamageDisplaying)
        {
            player1DamageDisplaying = true;
            ShowDamage(false);
        }
        if (player2DamageStack.Count != 0 && !player2DamageDisplaying)
        {
            Debug.Log("display p2 damage");
            player2DamageDisplaying = true;
            ShowDamage(true);
        }
    }

    public void SetAnimator(bool player, string wolfType)
    {
        if (!player)
        {
            player1obj.GetComponent<SpriteRenderer>().sprite = Resources.Load($"Wolves/Wolf_{wolfType}") as Sprite;
            player1animator.runtimeAnimatorController = Resources.Load($"Animations/BattleWolf{wolfType}") as RuntimeAnimatorController;
        }
        else
        {
            player2obj.GetComponent<SpriteRenderer>().sprite = Resources.Load($"Wolves/Wolf_{wolfType}") as Sprite;
            player2animator.runtimeAnimatorController = Resources.Load($"Animations/BattleWolf{wolfType}") as RuntimeAnimatorController;
        }
    }

    private void ShowDamage(bool player)
    {
        TextMeshProUGUI playerDamage;
        Stack<string> stack;
        Animator animator;
        if (!player) 
        { 
            playerDamage = player1Damage; 
            stack = player1DamageStack;
            animator = player1animator;
        }
        else 
        { 
            playerDamage = player2Damage; 
            stack = player2DamageStack;
            animator = player2animator;
        }

        string text = stack.Pop();
        //if (text[1] == '+') { animator.SetTrigger("heal"); }
        //else { animator.SetTrigger("take_damage"); }

        playerDamage.text = text;
        playerDamage.CrossFadeAlpha(1f, 0f, false);
        playerDamage.CrossFadeAlpha(0f, 1f, false);
        StartCoroutine(WaitForFade(player));
    }

    private IEnumerator WaitForFade(bool player)
    {
        yield return new WaitForSeconds(1f);
        if (!player) { player1DamageDisplaying = false; }
        else { player2DamageDisplaying = false; }
    }

    public void SetSkillButtonText(System.Type skillType1, System.Type skillType2, 
                                   System.Type skillType3, System.Type skillType4)
    {
        TextMeshProUGUI skill1text = playerSkill1.GetComponentInChildren<TextMeshProUGUI>();
        TextMeshProUGUI skill2text = playerSkill2.GetComponentInChildren<TextMeshProUGUI>();
        TextMeshProUGUI skill3text = playerSkill3.GetComponentInChildren<TextMeshProUGUI>();
        TextMeshProUGUI skill4text = playerSkill4.GetComponentInChildren<TextMeshProUGUI>();

        Skill skillInst1 = (Skill)Activator.CreateInstance(skillType1);
        Skill skillInst2 = (Skill)Activator.CreateInstance(skillType2);
        Skill skillInst3 = (Skill)Activator.CreateInstance(skillType3);
        Skill skillInst4 = (Skill)Activator.CreateInstance(skillType4);

        skill1text.text = SkillDescriptions.skillDescriptions[skillInst1.skillId].name;
        skill2text.text = SkillDescriptions.skillDescriptions[skillInst2.skillId].name;
        skill3text.text = SkillDescriptions.skillDescriptions[skillInst3.skillId].name;
        skill4text.text = SkillDescriptions.skillDescriptions[skillInst4.skillId].name;
    }

    private void DisplayHP(int currentPlayerHP, int maxPlayerHP, bool player)
    {
        TextMeshProUGUI playerHP;
        Animator animator;
        GameObject HPbar;
        if (!player) { playerHP = player1HP; animator = player1animator; HPbar = player1HPbar; }
        else { playerHP = player2HP; animator = player2animator; HPbar = player2HPbar; }

        playerHP.text = $"HP: {currentPlayerHP}/{maxPlayerHP}";
        float remHP = (float)currentPlayerHP / (float)maxPlayerHP;
        HPbar.transform.localScale = new Vector3(remHP, 1, 1);
        HPbar.transform.localPosition = new Vector3((remHP - 1)/2f, 0, 0); 
        if (currentPlayerHP == 0) { animator.SetTrigger("lose"); }
    }

    private void DisplayDamage(int damage, bool player, bool negative)
    {
        if (!player) { player1DamageStack.Push(negative ? $" -{damage}" : $" +{damage}"); }
        else { player2DamageStack.Push(negative ? $" -{damage}" : $" +{damage}"); }
    }

    private void DisplayAttack(Skill skill, bool player)
    {
        TextMeshProUGUI playerAttack;
        Animator animator1; Animator animator2;
        if (!player) { playerAttack = player1Attack; animator1 = player1animator; animator2 = player2animator; }
        else { playerAttack = player2Attack; animator1 = player2animator; animator2 = player1animator; }

        if (skill.category == SkillCategory.Damage)
        {
            animator1.SetTrigger("attack");
            animator2.SetTrigger("take_damage");
        }
        else if (skill.category == SkillCategory.Heal)
        {
            animator1.SetTrigger("heal");
        }
            playerAttack.text = SkillDescriptions.skillDescriptions[skill.skillId].name;
        playerAttack.CrossFadeAlpha(1f, 0f, false);
        playerAttack.CrossFadeAlpha(0f, 1f, false);
    }

    private void DisplayEffects(LingeringSkill[] skills, bool player)
    {
        TextMeshProUGUI playerEffects;
        if (!player) { playerEffects = player1Effects; }
        else { playerEffects = player2Effects; }

        string text = "";
        foreach (LingeringSkill skill in skills)
        {
            if (skill != null && skill.isActive)
            {
                text += SkillDescriptions.skillDescriptions[skill.skillId].effect_name;
                text += $" {skill.remainingTicks}/{skill.totalTicks} \n";
            }
        }
        playerEffects.text = text;
    }

    public void ShowEndCombatPopup(string winnerName, int remainingHP, int maxHP, float xpReward, int moneyReward)
    {
        player1HP.gameObject.SetActive(false);
        player2HP.gameObject.SetActive(false);
        player1Damage.gameObject.SetActive(false);
        player2Damage.gameObject.SetActive(false);
        player1Attack.gameObject.SetActive(false);
        player2Attack.gameObject.SetActive(false);
        player1Effects.gameObject.SetActive(false);
        player2Effects.gameObject.SetActive(false);

        playerSkill1.gameObject.SetActive(false);
        playerSkill2.gameObject.SetActive(false);
        playerSkill3.gameObject.SetActive(false);
        playerSkill4.gameObject.SetActive(false);

        winnerText.text = $"{winnerName} Wins!";
        remainingHPText.text = $"HP Left: {remainingHP}/{maxHP}";
        
        /*usedSkillsText.text = usedSkills.Count > 0 
            ? "Used Skills:\n" + string.Join(", ", usedSkills) 
            : "Used Skills: None";*/

        rewardsText.text = xpReward > 0 || moneyReward > 0
            ? $"Rewards:\n+{xpReward:0} XP | +{moneyReward} Coins"
            : "Rewards:\nNone";

        endCombatPopup.SetActive(true);
    }
    
    
    private void ReturnToHome()
    {
        SceneManager.LoadScene(homeSceneName);
    }
}