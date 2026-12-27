using UnityEngine;

public class HudPercentageBar : MonoBehaviour
{
    public RectTransform rectTransform;

    public void SetPercetage(float percentage)
    {
        rectTransform.sizeDelta = new Vector2(percentage, rectTransform.sizeDelta.y);
    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
