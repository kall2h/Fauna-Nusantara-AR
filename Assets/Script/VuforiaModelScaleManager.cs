
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;

public class VuforiaModelScaleManager : MonoBehaviour
{
    [Header("Scale Text")]
    public TMP_Text scaleText;
    public Slider scaleSlider;

    public float minScale = 0.5f;
    public float maxScale = 2f;

    private Transform activeModel;

    private Dictionary<Transform, Vector3> originalScales =
        new Dictionary<Transform, Vector3>();

    private List<Transform> trackedModels =
        new List<Transform>();

    void Start()
    {
        scaleSlider.minValue = minScale;
        scaleSlider.maxValue = maxScale;
        scaleSlider.value = 1f;

        scaleSlider.onValueChanged.AddListener(ChangeScale);
    }

    public void SetTargetTracking(Transform model, bool detected)
    {
        if (model == null) return;

        if (detected)
        {
            if (!originalScales.ContainsKey(model))
                originalScales.Add(model, model.localScale);

            trackedModels.Remove(model);
            trackedModels.Add(model);

            activeModel = model;

            scaleSlider.SetValueWithoutNotify(1f);
            ChangeScale(1f);
        }
        else
        {
            trackedModels.Remove(model);

            if (activeModel == model)
            {
                activeModel = trackedModels.Count > 0
                    ? trackedModels[trackedModels.Count - 1]
                    : null;

                if (activeModel != null)
                {
                    scaleSlider.SetValueWithoutNotify(1f);
                    ChangeScale(1f);
                }
            }
        }
    }

    public void ChangeScale(float value)
    {
        if (activeModel == null) return;

        if (!originalScales.ContainsKey(activeModel))
            originalScales.Add(activeModel, activeModel.localScale);

        // Mengubah ukuran model
        activeModel.localScale =
            originalScales[activeModel] * value;

        // Mengubah tulisan ukuran
        if (scaleText != null)
        {
            scaleText.text = value.ToString("0.0") + "X";
        }
    }
}
