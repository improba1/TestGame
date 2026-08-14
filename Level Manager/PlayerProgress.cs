using UnityEngine;
using TMPro; 
using UnityEngine.UI;
using System.Collections;
using ButchersGames; 

public class PlayerProgress : MonoBehaviour
{
    private Vector3 originalTextScale = Vector3.zero;
    public TextMeshProUGUI statusTitleText; 
    public string[] statusNames = new string[] { "БЕДНЫЙ", "СОСТОЯТЕЛЬНЫЙ", "БОГАТЫЙ", "СУПЕРБОГАТЫЙ" };
    
    public float punchScaleMultiplier = 1.6f;     public float punchDuration = 0.35f;       
    private Coroutine punchCoroutine;
    public LoseScreenManager loseManager; 
    public GameObject[] playerModels;
    public Animator playerAnimator; 
    public PlayerMovement playerMovement; 
    private int currentModelIndex = 0;

    public GameObject gameUIPanel; 
    public TextMeshProUGUI levelText; 
    public TextMeshProUGUI totalScoreText; 

    public Slider overheadProgressBar; 
    public TextMeshProUGUI floatingComboText; 

    public float sliderFillSpeed = 10f; 
    private float targetSliderValue = 0f; 

    public AudioSource playerAudioSource;
    public AudioClip levelUpSound; 
    public AudioClip loseSound;    

    public int totalScore = 40; 
    private float currentProgress = 0f;
    private float progressToNextLevel = 100f; 

    private int comboScore = 0;
    private float comboResetDelay = 0.5f;
    private Coroutine comboCoroutine;

    private void Start()
    {
        if (LevelManager.Default != null)
            LevelManager.Default.OnLevelStarted += OnGameStarted;

        UpdateModels();
        totalScoreText.text = totalScore.ToString();
        floatingComboText.gameObject.SetActive(false); 
        if (gameUIPanel) gameUIPanel.SetActive(false); 
    }

    private void OnDestroy()
    {
        if (LevelManager.Default != null)
            LevelManager.Default.OnLevelStarted -= OnGameStarted;
    }

    private void OnGameStarted()
    {
        if (gameUIPanel) gameUIPanel.SetActive(true);
        levelText.text = "УРОВЕНЬ " + LevelManager.CurrentLevel;
    }

    private void Update()
    {
        if (overheadProgressBar != null)
        {
            overheadProgressBar.value = Mathf.Lerp(overheadProgressBar.value, targetSliderValue, Time.deltaTime * sliderFillSpeed);
        }
    }

    public void AddProgress(int scoreChange, float progressChange)
    {
        totalScore += scoreChange;
        if (totalScore < 0) totalScore = 0;
        totalScoreText.text = totalScore.ToString();

        comboScore += scoreChange;
        ShowComboText();

        currentProgress += progressChange;

        if (currentModelIndex == 0 && currentProgress < 0f)
        {
            TriggerLose();
            currentProgress = 0f;
            targetSliderValue = 0f;
            return; 
        }

        if (currentProgress >= progressToNextLevel)
        {
            currentProgress -= progressToNextLevel; 
            ChangeModel(1);
        }
        else if (currentProgress < 0f)
        {
            currentProgress = progressToNextLevel + currentProgress;
            ChangeModel(-1);
        }

        if (currentModelIndex == playerModels.Length - 1 && currentProgress > progressToNextLevel)
            currentProgress = progressToNextLevel;

        targetSliderValue = currentProgress / progressToNextLevel;
    }

    private void ShowComboText()
    {
        floatingComboText.gameObject.SetActive(true);
        floatingComboText.text = (comboScore > 0 ? "+" : "") + comboScore.ToString();
        
        if (comboCoroutine != null) StopCoroutine(comboCoroutine);
        comboCoroutine = StartCoroutine(ResetComboRoutine());
    }

    private IEnumerator ResetComboRoutine()
    {
        yield return new WaitForSeconds(comboResetDelay);
        comboScore = 0;
        floatingComboText.gameObject.SetActive(false);
    }

    private void ChangeModel(int direction)
    {
        currentModelIndex += direction;
        currentModelIndex = Mathf.Clamp(currentModelIndex, 0, playerModels.Length - 1);
        UpdateModels();

        if (playerAnimator != null)
            playerAnimator.SetInteger("EvolutionLevel", currentModelIndex);

        UpdateStatusText(true);
        if (direction > 0 && playerAudioSource != null && levelUpSound != null)
        {
            playerAudioSource.PlayOneShot(levelUpSound);
        }
    }

    private void UpdateStatusText(bool allowAnimation)
    {
        if (statusTitleText == null || statusNames.Length == 0) return;

        int index = Mathf.Clamp(currentModelIndex, 0, statusNames.Length - 1);
        statusTitleText.text = statusNames[index];

        if (allowAnimation && index == 2) 
        {
            if (punchCoroutine != null) StopCoroutine(punchCoroutine);
            punchCoroutine = StartCoroutine(PunchTextRoutine());
        }
    }

    private IEnumerator PunchTextRoutine()
    {
        if (statusTitleText == null) yield break;

        Transform textTransform = statusTitleText.transform;

        if (originalTextScale == Vector3.zero)
        {
            originalTextScale = textTransform.localScale;
        }

        Vector3 initialScale = originalTextScale;
        Vector3 maxScale = initialScale * punchScaleMultiplier; 

        float halfDuration = punchDuration / 2f;
        float elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / halfDuration);
            textTransform.localScale = Vector3.Lerp(initialScale, maxScale, t);
            yield return null;
        }

        elapsed = 0f;

        while (elapsed < halfDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, elapsed / halfDuration);
            textTransform.localScale = Vector3.Lerp(maxScale, initialScale, t);
            yield return null;
        }

        textTransform.localScale = initialScale;
    }

    public void UpdateModels()
{
    for (int i = 0; i < playerModels.Length; i++)
    {
        if (playerModels[i] != null)
        {
            playerModels[i].SetActive(i == currentModelIndex);
        }
    }
}

    private void TriggerLose()
    {
        if (playerMovement != null) playerMovement.enabled = false;
        
        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null) rb.linearVelocity = Vector3.zero;

        if (playerAnimator != null) playerAnimator.SetTrigger("Lose");
        if (playerAudioSource != null && loseSound != null) playerAudioSource.PlayOneShot(loseSound);

        if (loseManager != null) loseManager.ShowLoseScreen();
    }

    public void ResetProgress()
    {
        UpdateStatusText(false);
        totalScore = 40;
        currentProgress = 0f;
        targetSliderValue = 0f;
        currentModelIndex = 0;

        totalScoreText.text = totalScore.ToString();
        if (overheadProgressBar != null) overheadProgressBar.value = 0f;

        UpdateModels();
        if (playerAnimator != null) playerAnimator.SetInteger("EvolutionLevel", 0);
    }
}