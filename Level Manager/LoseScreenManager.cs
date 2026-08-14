using UnityEngine;
using TMPro;
using System.Collections;
using ButchersGames;

public class LoseScreenManager : MonoBehaviour
{
    public TextMeshProUGUI topTitleText; 
    public RectTransform redSemicircle; 
    public Vector2 semicircleHiddenPos = new Vector2(0, 500);
    public Vector2 semicircleTargetPos = new Vector2(0, 0);
    public float slideSpeed = 4f;
    public GameObject loseMiddlePanel; 
    public PlayerProgress playerProgress;
    public PlayerMovement playerMovement;
    public GameObject tutorialUI; 

    private void Start()
    {
        loseMiddlePanel.SetActive(false);
        if (redSemicircle != null) redSemicircle.anchoredPosition = semicircleHiddenPos;
    }

    public void ShowLoseScreen()
    {
        topTitleText.text = "ВЫ ПРОИГРАЛИ";
        StartCoroutine(LoseAnimationRoutine());
    }

    private IEnumerator LoseAnimationRoutine()
    {
        float t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime * slideSpeed;
            redSemicircle.anchoredPosition = Vector2.Lerp(semicircleHiddenPos, semicircleTargetPos, Mathf.SmoothStep(0, 1, t));
            yield return null;
        }
        loseMiddlePanel.SetActive(true);
    }

    public void RetryLevel()
    {
        LevelManager.Default.RestartLevel();
    }
}