
using UnityEngine;
using Vuforia;

public class VuforiaAnimalTarget : MonoBehaviour
{
    [Header("Animal Information")]
    public string animalName;

    [Header("Animal Model")]
    public Transform animalModel;

    [Header("UI Reference")]
    public AnimalDetectionUI detectionUI;

    private ObserverBehaviour observer;
    private bool isDetected = false;

    private void Awake()
    {
        observer = GetComponent<ObserverBehaviour>();
    }

    private void OnEnable()
    {
        if (observer != null)
            observer.OnTargetStatusChanged +=
                OnTargetStatusChanged;
    }

    private void OnDisable()
    {
        if (observer != null)
            observer.OnTargetStatusChanged -=
                OnTargetStatusChanged;

        if (isDetected && detectionUI != null)
        {
            detectionUI.RemoveAnimalDetected(animalName);
            isDetected = false;
        }
    }

    private void OnTargetStatusChanged(
        ObserverBehaviour behaviour,
        TargetStatus status)
    {
        bool detected =
            status.Status == Status.TRACKED ||
            status.Status == Status.EXTENDED_TRACKED;

        if (detected && !isDetected)
        {
            isDetected = true;

            detectionUI.SetAnimalDetected(
                animalName, animalModel);
        }
        else if (!detected && isDetected)
        {
            isDetected = false;

            detectionUI.RemoveAnimalDetected(animalName);
        }
    }
}
