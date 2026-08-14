using UnityEngine;
using TMPro;

public class MultiplierGauge : MonoBehaviour
{
    public Transform arrow; 
    public TextMeshProUGUI adButtonText; 

    public float swingSpeed = 3f; 
    public float maxAngle = 85f;

    public float border2to3 = 40f;
    public float border3to4 = 0f;
    public float border4to5 = -40f;

    private bool isRunning = false;
    private int currentMultiplier = 2;

    public void StartGauge(int reward)
    {
        isRunning = true;
    }

    private void Update()
    {
        if (!isRunning) return;

        float angle = Mathf.Sin(Time.time * swingSpeed) * maxAngle;
        arrow.localRotation = Quaternion.Euler(0, 0, angle);

        if (angle > border2to3) 
            currentMultiplier = 2;
        else if (angle > border3to4) 
            currentMultiplier = 3; 
        else if (angle > border4to5) 
            currentMultiplier = 4;
        else 
            currentMultiplier = 5; 

        adButtonText.text = $"X{currentMultiplier}";
    }

    public int StopAndGetMultiplier()
    {
        isRunning = false; 
        return currentMultiplier;
    }
}