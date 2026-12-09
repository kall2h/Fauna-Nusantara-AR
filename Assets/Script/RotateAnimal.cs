
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class AnimalDetectionUI : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject notDetectedPanel;
    public GameObject detectedPanel;

    [Header("Animal Name")]
    public TMP_Text animalNameText;

    [Header("Rotation")]
    public float rotationAngle = 90f;

    private HashSet<string> detectedAnimals =
        new HashSet<string>();

    private Transform currentAnimalModel;

    public void SetAnimalDetected(
        string animalName, Transform animalModel)
    {
        detectedAnimals.Add(animalName);
        currentAnimalModel = animalModel;
        UpdateUI();
    }

    public void RemoveAnimalDetected(string animalName)
    {
        detectedAnimals.Remove(animalName);
        UpdateUI();
    }

    public void RotateCurrentModel()
    {
        if (currentAnimalModel == null)
            return;

        currentAnimalModel.Rotate(
            Vector3.up,
            rotationAngle,
            Space.Self
        );
    }

    private void UpdateUI()
    {
        bool isDetected = detectedAnimals.Count > 0;

        notDetectedPanel.SetActive(!isDetected);
        detectedPanel.SetActive(isDetected);

        if (isDetected)
            animalNameText.text =
                string.Join(", ", detectedAnimals);
        else
            animalNameText.text = "";

        if (!isDetected)
            currentAnimalModel = null;
    }
}
