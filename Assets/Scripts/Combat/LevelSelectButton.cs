using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class LevelSelectButton : MonoBehaviour
{
    [SerializeField] public int level;
    [SerializeField] private BattleManager battleManager;

    private void Start()
    {
        Button button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);

        if (level > 1 && !WolfSessionData.beatLevels[level - 1])
        {
            button.enabled = false;
        }
    }

    private void OnClick()
    {
        battleManager.StartCombat(level);
        transform.parent.gameObject.SetActive(false);
    }
}