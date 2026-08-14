using UnityEngine;
using System.Collections;

public class DoorTrigger : MonoBehaviour
{
    public Transform leftDoor;
    public Transform rightDoor;
    public bool isFlag = false;
    public float leftDoorAngle = -90f;
    public float rightDoorAngle = 90f;
    public float openDuration = 0.25f;

    private bool isOpened = false;
    public AudioSource doorAudioSource;
    public AudioClip doorOpenSound;

    private void OnTriggerEnter(Collider other)
    {
        if (!isOpened && other.CompareTag("Player"))
        {
            isOpened = true;
            if (doorAudioSource != null && doorOpenSound != null)
            {
                doorAudioSource.PlayOneShot(doorOpenSound);
            }
            StartCoroutine(OpenDoorsRoutine());
        }
    }

    private IEnumerator OpenDoorsRoutine()
    {
        Quaternion leftStart = leftDoor.rotation;
        Quaternion rightStart = rightDoor.rotation;
        
        Quaternion leftEnd;
        Quaternion rightEnd;

        if (isFlag)
        {
            leftEnd = leftStart * Quaternion.Euler(0, 0, leftDoorAngle);
            rightEnd = rightStart * Quaternion.Euler(0, 0, rightDoorAngle);
        }
        else
        {
            leftEnd = leftStart * Quaternion.Euler(0, leftDoorAngle, 0);
            rightEnd = rightStart * Quaternion.Euler(0, rightDoorAngle, 0);
        }
        

        float time = 0f;

        while (time < openDuration)
        {
            time += Time.deltaTime;
            float t = time / openDuration;
            t = Mathf.SmoothStep(0f, 1f, t);

            if (leftDoor != null) 
                leftDoor.rotation = Quaternion.Slerp(leftStart, leftEnd, t);
                
            if (rightDoor != null) 
                rightDoor.rotation = Quaternion.Slerp(rightStart, rightEnd, t);

            yield return null; 
        }

        if (leftDoor != null) leftDoor.rotation = leftEnd;
        if (rightDoor != null) rightDoor.rotation = rightEnd;
    }
}