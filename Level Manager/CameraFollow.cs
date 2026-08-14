using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0, 3.5f, -5f);
    [SerializeField] private float followSpeed = 10f;
    [SerializeField] private float rotationSpeed = 10f;
    
    [SerializeField] private float cameraTiltX = 15f; 

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 targetPosition = target.position + target.rotation * offset;
        transform.position = Vector3.Lerp(transform.position, targetPosition, followSpeed * Time.deltaTime);
        Quaternion targetRotation = Quaternion.Euler(cameraTiltX, target.eulerAngles.y, 0);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }
}