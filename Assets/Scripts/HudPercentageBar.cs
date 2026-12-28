using UnityEngine;

public class HudPercentageBar : MonoBehaviour
{
    public RectTransform rectTransform;
    private Vector2 initialposition;
    private float width;
    private float somepositionValue;
    public void SetPercetage(float percentage)
    {
        //percentage = 1f - percentage;
        rectTransform.sizeDelta = new Vector2(percentage * width, rectTransform.sizeDelta.y);
        rectTransform.anchoredPosition = new Vector2(initialposition.x - somepositionValue + percentage * somepositionValue, initialposition.y);
    }
    void Start()
    {
        initialposition = rectTransform.anchoredPosition;
        width = rectTransform.sizeDelta.x;
        somepositionValue = width * 0.5f * rectTransform.localScale.x;
    }
}
