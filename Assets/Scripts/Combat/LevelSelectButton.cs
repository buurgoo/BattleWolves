using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class LevelSelectButton : MonoBehaviour
{
    [SerializeField] public int level;
    [SerializeField] private BattleManager battleManager;

    private Sprite nextLevel;
    private Sprite previousLevel;

    private void Start()
    {
        nextLevel = Resources.Load("UI/level_select_button2", typeof(Sprite)) as Sprite;
        previousLevel = Resources.Load("UI/level_select_button1", typeof(Sprite)) as Sprite;

        Button button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);


        //GetComponent<Image>().sprite = previousLevel;
        if (WolfSessionData.beatLevels[level - 1])
        {
            GetComponent<Image>().sprite = previousLevel;
        }
        else if (level > 12 && WolfSessionData.beatLevels[11])
        {
            GetComponent<Image>().sprite = nextLevel;
        }
        else if (level > 1 && !WolfSessionData.beatLevels[level - 2])
        {
            button.enabled = false;
            gameObject.SetActive(false);
        }
        else { GetComponent<Image>().sprite = nextLevel; }
    }

    private void OnClick()
    {
        battleManager.StartCombat(level);
        transform.parent.gameObject.SetActive(false);
    }
}