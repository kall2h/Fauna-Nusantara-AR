
using UnityEngine;
using TMPro;
using System.Collections;

public class AnimalInfoPopup : MonoBehaviour
{
    [Header("Popup UI")]
    public RectTransform popupPanel;
    public CanvasGroup canvasGroup;

    [Header("Information Text")]
    public TMP_Text titleText;
    public TMP_Text habitatText;
    public TMP_Text descriptionText;

    [Header("Animation")]
    public float animationDuration = 0.4f;

    private Vector2 hiddenPosition;
    private Vector2 shownPosition = Vector2.zero;

    private Coroutine animationCoroutine;
    private bool isOpen = false;

    void Start()
    {
        hiddenPosition = new Vector2(
            0,
            -popupPanel.rect.height
        );

        popupPanel.anchoredPosition = hiddenPosition;
        canvasGroup.alpha = 0;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    // Mengisi informasi hewan
    public void SetAnimalInfo(
        string animalName,
        string habitat,
        string description)
    {
        titleText.text = animalName;
        habitatText.text = habitat;
        descriptionText.text = description;
    }

    // Dipanggil tombol Info
    public void TogglePopup()
    {
        if (isOpen)
            ClosePopup();
        else
            ShowPopup();
    }

    public void ShowPopup()
    {
        isOpen = true;
        AnimatePopup(shownPosition, 1);
    }

    public void ClosePopup()
    {
        isOpen = false;
        AnimatePopup(hiddenPosition, 0);
    }

    void AnimatePopup(Vector2 targetPosition, float targetAlpha)
    {
        if (animationCoroutine != null)
            StopCoroutine(animationCoroutine);

        animationCoroutine = StartCoroutine(
            SlideAnimation(targetPosition, targetAlpha)
        );
    }

    IEnumerator SlideAnimation(
        Vector2 targetPosition,
        float targetAlpha)
    {
        Vector2 startPosition = popupPanel.anchoredPosition;
        float startAlpha = canvasGroup.alpha;
        float elapsed = 0;

        canvasGroup.interactable = targetAlpha > 0;
        canvasGroup.blocksRaycasts = targetAlpha > 0;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / animationDuration
            );

            // Animasi smooth
            float smoothT = Mathf.SmoothStep(0, 1, t);

            popupPanel.anchoredPosition = Vector2.Lerp(
                startPosition,
                targetPosition,
                smoothT
            );

            canvasGroup.alpha = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                smoothT
            );

            yield return null;
        }

        popupPanel.anchoredPosition = targetPosition;
        canvasGroup.alpha = targetAlpha;

        animationCoroutine = null;
    }
}
