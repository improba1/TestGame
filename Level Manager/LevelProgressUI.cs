using UnityEngine;
using UnityEngine.UI; 
using ButchersGames; 

public class LevelProgressUI : MonoBehaviour
{
    public Image[] levelDots;
    public Color activeColor = Color.green;
    public Color inactiveColor = Color.white; 

    private void Start()
    {
        UpdateDots();
    }

    private void UpdateDots()
    {
        if (levelDots.Length == 0) return;

        int currentLevel = LevelManager.CurrentLevel;
        int activeDotIndex = (currentLevel - 1) % levelDots.Length;

        for (int i = 0; i < levelDots.Length; i++)
        {
            if (i <= activeDotIndex)
            {
                levelDots[i].color = activeColor;
            }
            else
            {
                levelDots[i].color = inactiveColor;
            }
        }
    }
}