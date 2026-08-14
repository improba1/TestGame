using UnityEngine;

public class PickupItem : MonoBehaviour
{
    public int scoreChange = 2; 
    
    public float progressChange = 15f; 

    public GameObject pickupEffectPrefab; 
    public AudioClip pickupSound;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerProgress progressScript = other.GetComponent<PlayerProgress>();
            if (progressScript != null)
            {
                progressScript.AddProgress(scoreChange, progressChange);
                if (pickupSound != null && progressScript.playerAudioSource != null)
                {
                    progressScript.playerAudioSource.PlayOneShot(pickupSound);
                }
            }

            if (pickupEffectPrefab != null)
            {
                Instantiate(pickupEffectPrefab, transform.position, Quaternion.identity);
            }

            Destroy(gameObject);
        }
    }
}