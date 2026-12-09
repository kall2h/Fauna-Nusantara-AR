
using UnityEngine;
using TMPro;
using System.Linq;
using System.Collections.Generic;

public class AnimalDetectorUI : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject notDetectedPanel;
    public GameObject detectedPanel;

    [Header("Animal Name")]
    public TMP_Text animalNameText;

    private HashSet<string> detectedAnimals =
        new HashSet<string>();

    private void Start()
    {
        UpdateUI();
    }

    public void SetAnimalDetected(string animalName)
    {
        detectedAnimals.Add(animalName);
        UpdateUI();
    }

    public void RemoveAnimalDetected(string animalName)
    {
        detectedAnimals.Remove(animalName);
        UpdateUI();
    }

    private void UpdateUI()
    {
        bool isDetected = detectedAnimals.Count > 0;

        notDetectedPanel.SetActive(!isDetected);
        detectedPanel.SetActive(isDetected);

        if (isDetected)
        {
            animalNameText.text = detectedAnimals.First();
        }
        else
        {
            animalNameText.text = "";
        }
    }
}
