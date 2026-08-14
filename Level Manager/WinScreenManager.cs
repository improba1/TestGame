using UnityEngine;
using TMPro;
using System.Collections;
using ButchersGames; 

public class WinScreenManager : MonoBehaviour
{
    public PlayerProgress playerProgress;
    public PlayerMovement playerMovement;
    public GameObject tutorialUI;
    public PlayerMovement player;
    public TextMeshProUGUI topTitleText; 
    public TextMeshProUGUI globalMoneyText; 

    public RectTransform blueSemicircle; 
    public Vector2 semicircleHiddenPos = new Vector2(0, 500); 
    public Vector2 semicircleTargetPos = new Vector2(0, 0);   
    public float slideSpeed = 4f;

    public GameObject winMiddlePanel; 
    public TextMeshProUGUI claimButtonText; 
    public GameObject continueButton;
    
    public MultiplierGauge multiplierGauge; 

    public GameObject flyingCoinPrefab;
    public Transform canvasTransform;  
    public RectTransform spawnPoint;   
    public RectTransform targetPoint;   
    public int coinsToSpawn = 10;      

    public AudioSource audioSource;
    public AudioClip coinClip;
    public AudioClip winClip;

    private int earnedMoney = 0;
    private int currentGlobalMoney = 0;

    private void Start()
    {
        winMiddlePanel.SetActive(false);
        blueSemicircle.anchoredPosition = semicircleHiddenPos;
        
        currentGlobalMoney = PlayerPrefs.GetInt("GlobalMoney", 0);
        UpdateGlobalMoneyUI();
    }

    public void ShowWinScreen(PlayerProgress progress)
    {
        if (audioSource != null)
        {
            audioSource.PlayOneShot(winClip);
        }
        Animator anim = player.GetComponentInChildren<Animator>();
        if (anim != null) anim.SetTrigger("Win");
        earnedMoney = progress != null ? progress.totalScore : 0;
        topTitleText.text = "ВЫ ПОБЕДИЛИ";
        claimButtonText.text = earnedMoney.ToString();

        if (multiplierGauge != null)
            multiplierGauge.StartGauge(earnedMoney);

        StartCoroutine(WinAnimationRoutine());
    }

    private IEnumerator WinAnimationRoutine()
    {
        float t = 0;
        while (t < 1f)
        {
            t += Time.deltaTime * slideSpeed;
            float lerpStep = Mathf.SmoothStep(0, 1, t);
            blueSemicircle.anchoredPosition = Vector2.Lerp(semicircleHiddenPos, semicircleTargetPos, lerpStep);
            yield return null;
        }
        winMiddlePanel.SetActive(true);
    }

    public void ClaimReward()
    {
        StartCoroutine(AddMoneyWithAnimationRoutine(earnedMoney));
    }

    public void ClaimRewardWithMultiplier()
    {
        int finalMultiplier = 1;
        if (multiplierGauge != null)
        {
            finalMultiplier = multiplierGauge.StopAndGetMultiplier();
        }
        StartCoroutine(AddMoneyWithAnimationRoutine(earnedMoney * finalMultiplier));
    }

    private IEnumerator AddMoneyWithAnimationRoutine(int totalAmountToAdd)
    {
        winMiddlePanel.GetComponent<CanvasGroup>().interactable = false;

        int amountPerCoin = totalAmountToAdd / coinsToSpawn;
        int remainder = totalAmountToAdd % coinsToSpawn;

        for (int i = 0; i < coinsToSpawn; i++)
        {
            GameObject coin = Instantiate(flyingCoinPrefab, canvasTransform);
            coin.GetComponent<RectTransform>().position = spawnPoint.position;
            
            bool isLast = (i == coinsToSpawn - 1);
            int moneyToGiveNow = amountPerCoin + (isLast ? remainder : 0);

            StartCoroutine(FlyCoin(coin.GetComponent<RectTransform>(), moneyToGiveNow, isLast));
            
            yield return new WaitForSeconds(0.05f);
        }
    }

    private IEnumerator FlyCoin(RectTransform coin, int moneyToAdd, bool isLast)
    {
        Vector3 startPos = coin.position;
        Vector3 randomOffset = new Vector3(Random.Range(-200f, 200f), Random.Range(-100f, 200f), 0);
        Vector3 midPos = startPos + randomOffset; 

        float time = 0;
        float duration = 0.5f;

        while (time < 1f)
        {
            time += Time.deltaTime / duration;
            Vector3 m1 = Vector3.Lerp(startPos, midPos, time);
            Vector3 m2 = Vector3.Lerp(midPos, targetPoint.position, time);
            coin.position = Vector3.Lerp(m1, m2, time);
            
            yield return null;
        }

        Destroy(coin.gameObject);

        if (audioSource != null && coinClip != null)
        {
            audioSource.PlayOneShot(coinClip);
        }

        currentGlobalMoney += moneyToAdd;
        PlayerPrefs.SetInt("GlobalMoney", currentGlobalMoney);
        UpdateGlobalMoneyUI();

        if (isLast)
        {
            yield return new WaitForSeconds(0.5f);
            winMiddlePanel.SetActive(false);
            if (continueButton != null) continueButton.SetActive(true);
        }
    }

    public void NextLevelContinue()
    {
        LevelManager.Default.NextLevel();
    }

    private void UpdateGlobalMoneyUI()
    {
        if (globalMoneyText != null) globalMoneyText.text = currentGlobalMoney.ToString();
    }
}