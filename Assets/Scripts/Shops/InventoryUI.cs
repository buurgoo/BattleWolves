using UnityEngine;
using UnityEditor;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [SerializeField] private HuntingGroundsItems food;
    [SerializeField] private TMP_Text countText;

    private void OnEnable()
    {
        Refresh();
    }

    public void Refresh()
    {
        int count = FridgeInventory.GetCount(food);
        countText.text = $"×{count}";
    }
}