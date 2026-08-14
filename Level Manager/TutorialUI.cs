using UnityEngine;
using ButchersGames;

public class TutorialUI : MonoBehaviour
{
    private void Start()
    {
        LevelManager.Default.OnLevelStarted += HideTutorial;
    }

    private void OnDestroy()
    {
        if (LevelManager.Default != null)
            LevelManager.Default.OnLevelStarted -= HideTutorial;
    }

    private void HideTutorial()
    {
        gameObject.SetActive(false);
    }
}