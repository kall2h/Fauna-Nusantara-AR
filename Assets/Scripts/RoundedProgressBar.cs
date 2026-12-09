using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
public class RoundedProgressBar : MonoBehaviour
{
    [Header("Atur Kelengkungan Shape (0 = Kotak, 1 = Kapsul Penuh)")]
    [Range(0f, 1f)]
    public float roundness = 1f;

    [Header("Preview Nilai Progress (0 - 1)")]
    [Range(0f, 1f)]
    public float progress = 0.1f;

    [Header("Referensi Komponen (Terisi Otomatis)")]
    public Image trackImage;
    public RectTransform fillMaskRect;
    public Image fillMaskImage;
    public RectTransform gradientRect;

    private void OnEnable()
    {
        ApplyVisuals();
    }

    private void OnValidate()
    {
        ApplyVisuals();
    }

    public void SetProgress(float value)
    {
        progress = Mathf.Clamp01(value);
        ApplyProgress();
    }

    public void ApplyVisuals()
    {
        ApplyRoundness();
        ApplyProgress();
    }

    private void ApplyRoundness()
    {
        // roundness 0 -> multiplier tinggi (sudut tajam), roundness 1 -> multiplier kecil (bulat penuh)
        float ppu = Mathf.Lerp(45f, 1.5f, Mathf.Pow(roundness, 0.45f));

        if (trackImage != null)
        {
            trackImage.type = Image.Type.Sliced;
            trackImage.pixelsPerUnitMultiplier = ppu;
        }

        if (fillMaskImage != null)
        {
            fillMaskImage.type = Image.Type.Sliced;
            fillMaskImage.pixelsPerUnitMultiplier = ppu;
        }
    }

    private void ApplyProgress()
    {
        if (fillMaskRect == null) return;

        float clamped = Mathf.Clamp01(progress);
        fillMaskRect.anchorMin = new Vector2(0f, 0f);
        fillMaskRect.anchorMax = new Vector2(clamped, 1f);
        fillMaskRect.offsetMin = Vector2.zero;
        fillMaskRect.offsetMax = Vector2.zero;

        // Jaga lebar gradient tetap selebar track penuh agar gradasi oranye -> emas -> hijau mulus
        if (gradientRect != null && trackImage != null)
        {
            float fullWidth = trackImage.rectTransform.rect.width;
            if (fullWidth > 1f)
            {
                gradientRect.anchorMin = new Vector2(0f, 0f);
                gradientRect.anchorMax = new Vector2(0f, 1f);
                gradientRect.pivot = new Vector2(0f, 0.5f);
                gradientRect.anchoredPosition = Vector2.zero;
                gradientRect.sizeDelta = new Vector2(fullWidth, 0f);
            }
        }
    }
}