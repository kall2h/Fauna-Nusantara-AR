
using UnityEngine;
using UnityEngine.UI;

public class ModelScaleSlider : MonoBehaviour
{
    [Header("Slider Settings")]
    public Slider scaleSlider;

    [Header("Model Settings")]
    public Transform targetModel;

    public float minScale = 0.5f;
    public float maxScale = 2f;

    private Vector3 originalScale;

    void Start()
    {
        if (targetModel != null)
        {
            originalScale = targetModel.localScale;
        }

        if (scaleSlider != null)
        {
            scaleSlider.minValue = minScale;
            scaleSlider.maxValue = maxScale;
            scaleSlider.value = 1f;

            scaleSlider.onValueChanged.AddListener(ChangeModelScale);
        }
    }

    public void ChangeModelScale(float value)
    {
        if (targetModel == null) return;

        targetModel.localScale = originalScale * value;
    }

    public void SetTargetModel(Transform newModel)
    {
        targetModel = newModel;

        if (targetModel != null)
        {
            originalScale = targetModel.localScale;

            if (scaleSlider != null)
                scaleSlider.SetValueWithoutNotify(1f);

            ChangeModelScale(1f);
        }
    }
}
