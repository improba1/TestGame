using System.Collections;
using UnityEngine;
using ButchersGames;

public class TutorialHand : MonoBehaviour
{
    [Header("Настройки движения")]
    public float moveDistance = 150f;
    public float moveSpeed = 3f;
    public float tiltAngle = 10f;

    private RectTransform rectTransform;
    private Vector2 initialPosition;
    private Coroutine moveCoroutine;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        initialPosition = rectTransform.anchoredPosition;
    }

    private void Start()
    {
        if (LevelManager.Default != null)
        {
            LevelManager.Default.OnLevelStarted += StopTutorial;
        }
    }

    private void OnEnable()
    {
        if (rectTransform != null)
        {
            rectTransform.anchoredPosition = initialPosition;
            rectTransform.localRotation = Quaternion.identity;
        }

        StartTutorial();
    }

    private void OnDisable()
    {
        StopTutorial();
    }

    private void OnDestroy()
    {
        if (LevelManager.Default != null)
        {
            LevelManager.Default.OnLevelStarted -= StopTutorial;
        }
    }

    private void StartTutorial()
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
        }
        moveCoroutine = StartCoroutine(MoveHandRoutine());
    }

    private void StopTutorial()
    {
        if (moveCoroutine != null)
        {
            StopCoroutine(moveCoroutine);
            moveCoroutine = null;
        }
    }

    private IEnumerator MoveHandRoutine()
    {
        while (true)
        {
            float sin = Mathf.Sin(Time.unscaledTime * moveSpeed);
            rectTransform.anchoredPosition = initialPosition + new Vector2(sin * moveDistance, 0f);

            float cos = Mathf.Cos(Time.unscaledTime * moveSpeed);
            rectTransform.localRotation = Quaternion.Euler(0f, 0f, -cos * tiltAngle);

            yield return null; 
        }
    }
}