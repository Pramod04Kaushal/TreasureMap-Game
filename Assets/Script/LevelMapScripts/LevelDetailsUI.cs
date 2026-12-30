
using TMPro;
using UnityEngine;

public class LevelDetailsUI : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_Text levelTitle;

    public void ShowLevel(int levelNumber)
    {
        levelTitle.text = "Level " + levelNumber;

        Debug.Log("Showing Level " + levelNumber);
    }
}
