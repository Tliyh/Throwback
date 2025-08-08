using UnityEngine;
using TMPro;

public class UpgradeCardUI : MonoBehaviour
{
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI kindText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI descriptionText;

    public void SetCard(string name, string kind, int currentLevel, int boostedLevel, string description)
    {
        nameText.text = name;
        kindText.text = kind;
        levelText.text = $"Lv{currentLevel} → Lv{boostedLevel}";
        descriptionText.text = description;
    }
}
