
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Events;

public class LevelNode : MonoBehaviour
{
    [Header("UI References")]
    public TMP_Text levelNumberText;
    public Button levelButton;
    public Image backgroundImage;

    [Header("Level Colors")]
    public Color unlockedColor = Color.green;
    public Color lockedColor = Color.gray;
    public Color completedColor = Color.yellow;

    private int levelNumber;

    public void Setup(
        int number,
        bool isUnlocked,
        bool isCompleted,
        UnityAction<int> onLevelSelected)
    {
        levelNumber = number;

        levelNumberText.text = number.ToString();

        // Keep existing level colours.
        if (isCompleted)
        {
            backgroundImage.color = completedColor;
        }
        else if (isUnlocked)
        {
            backgroundImage.color = unlockedColor;
        }
        else
        {
            backgroundImage.color = lockedColor;
        }

        // IMPORTANT: Allow locked levels to be clicked.
        levelButton.interactable = true;

        // Remove old listeners.
        levelButton.onClick.RemoveAllListeners();

        // Allow every level to open its details.
        levelButton.onClick.AddListener(() =>
        {
            Debug.Log("Clicked Level: " + levelNumber);

            onLevelSelected?.Invoke(levelNumber);
        });
    }
}
