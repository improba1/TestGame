using UnityEngine;

public class FinishTrigger : MonoBehaviour
{
    public WinScreenManager winManager;
    public AudioSource finishAudioSource;
    public AudioClip winSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement pm = other.GetComponent<PlayerMovement>();
            if (pm != null) pm.enabled = false;

            Rigidbody rb = other.GetComponent<Rigidbody>();
            if (rb != null) rb.linearVelocity = Vector3.zero;

            if (finishAudioSource != null && winSound != null)
            {
                finishAudioSource.PlayOneShot(winSound);
            }
            if (winManager != null)
            {
                PlayerProgress progress = other.GetComponent<PlayerProgress>();
                winManager.ShowWinScreen(progress);
            }
            
            GetComponent<Collider>().enabled = false;
        }
    }
}