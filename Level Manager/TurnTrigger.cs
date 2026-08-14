using UnityEngine;

public class TurnTrigger : MonoBehaviour
{
    public float targetAngle = 90f;
    
    public float turnDuration = 0.4f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement pm = other.GetComponent<PlayerMovement>();
            if (pm != null)
            {
                pm.Turn(targetAngle, turnDuration);
                GetComponent<Collider>().enabled = false; 
            }
        }
    }
}