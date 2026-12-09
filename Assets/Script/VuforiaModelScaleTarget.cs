
using UnityEngine;
using Vuforia;

public class VuforiaModelScaleTarget : MonoBehaviour
{
    [Header("Scale Manager")]
    public VuforiaModelScaleManager scaleManager;
    public Transform modelRoot;

    [Header("Animal Information")]
    public AnimalInfoPopup infoPopup;

    public string animalName;

    [TextArea(2, 4)]
    public string habitat;

    [TextArea(4, 8)]
    public string description;

    private ObserverBehaviour observer;

    void Awake()
    {
        observer = GetComponent<ObserverBehaviour>();
    }

    void OnEnable()
    {
        if (observer != null)
            observer.OnTargetStatusChanged += OnTargetStatusChanged;
    }

    void OnDisable()
    {
        if (observer != null)
            observer.OnTargetStatusChanged -= OnTargetStatusChanged;
    }

    private void OnTargetStatusChanged(
        ObserverBehaviour behaviour,
        TargetStatus status)
    {
        bool detected =
            status.Status == Status.TRACKED ||
            status.Status == Status.EXTENDED_TRACKED;

        if (scaleManager != null)
            scaleManager.SetTargetTracking(modelRoot, detected);

        if (detected && infoPopup != null)
        {
            infoPopup.SetAnimalInfo(
                animalName,
                habitat,
                description
            );
        }
    }
}
