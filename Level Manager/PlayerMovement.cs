using UnityEngine;
using UnityEngine.InputSystem;
using ButchersGames;
using System.Collections;

public class PlayerMovement : MonoBehaviour
{
    public Transform visualsTransform; 
    public float maxTilt = 30f;
    public float tiltSpeed = 10f; 

    private Animator animator;
    [SerializeField] private float forwardSpeed = 5f;
    [SerializeField] private float swerveSpeed = 0.5f;

    private Rigidbody rb;
    private bool isPlaying = false;
    private Vector2 lastTouchPosition;
    private float currentSwerveDelta = 0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        animator = GetComponentInChildren<Animator>(); 
    }

    private void Start()
    {
        if (LevelManager.Default != null)
            LevelManager.Default.OnLevelStarted += StartMoving;
    }

    private void OnDestroy()
    {
        if (LevelManager.Default != null)
            LevelManager.Default.OnLevelStarted -= StartMoving;
    }

    private void StartMoving() 
    {
        isPlaying = true;
        if (animator != null) animator.SetBool("IsPlaying", true);
    }

    private void Update()
    {
        if (Pointer.current == null) return;

        if (!isPlaying)
        {
            if (Pointer.current.press.wasPressedThisFrame)
                LevelManager.Default.StartLevel();
            return;
        }

        HandleSwerveInput();
    }

    private void HandleSwerveInput()
    {
        var pointer = Pointer.current;

        if (pointer.press.wasPressedThisFrame)
        {
            lastTouchPosition = pointer.position.ReadValue();
        }
        else if (pointer.press.isPressed)
        {
            Vector2 currentTouchPosition = pointer.position.ReadValue();
            float deltaX = currentTouchPosition.x - lastTouchPosition.x;
            
            currentSwerveDelta = deltaX * swerveSpeed;
            lastTouchPosition = currentTouchPosition;
        }
        else if (pointer.press.wasReleasedThisFrame)
        {
            currentSwerveDelta = 0f;
        }
    }

    public void ResetPlayer()
    {
        isPlaying = false;
        this.enabled = true;
        
        transform.position = Vector3.zero;
        transform.rotation = Quaternion.identity;
        rb.linearVelocity = Vector3.zero;
        
        if (visualsTransform != null) visualsTransform.localRotation = Quaternion.identity;
        
        Animator anim = GetComponentInChildren<Animator>();
        if (anim != null) 
        {
            anim.SetBool("IsPlaying", false);
            anim.Play("Idle", 0, 0f);
        }
    }

    private void FixedUpdate()
    {
        if (!isPlaying) return;

        Vector3 forwardMove = transform.forward * forwardSpeed * Time.fixedDeltaTime;
        Vector3 sidewaysMove = transform.right * currentSwerveDelta * Time.fixedDeltaTime;
        rb.MovePosition(rb.position + forwardMove + sidewaysMove);
        currentSwerveDelta = 0f;
    }

    public void Turn(float targetAngle, float duration)
    {
        StartCoroutine(TurnRoutine(targetAngle, duration));
    }

    private IEnumerator TurnRoutine(float targetAngle, float duration)
    {
        Quaternion startRotation = rb.rotation;
        Quaternion targetRotation = startRotation * Quaternion.Euler(0, targetAngle, 0);
        float time = 0;

        while (time < duration)
        {
            rb.MoveRotation(Quaternion.Slerp(startRotation, targetRotation, time / duration));
            time += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate(); 
        }
        rb.MoveRotation(targetRotation);
    }
}