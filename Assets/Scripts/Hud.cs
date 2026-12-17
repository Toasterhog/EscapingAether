using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class HudIconRow : MonoBehaviour
{
    public GameObject canvas;
    [FormerlySerializedAs("healthIcon")] public GameObject Icon;
    [FormerlySerializedAs("healthIcons")] private readonly List<GameObject> iconList = new();

    public void SetAmountDisplayed(int num)
    {
        Debug.Log("set icon num: "+num);
        for (int i = iconList.Count; i < num; i = iconList.Count)
        {
            GameObject ic = Instantiate(Icon);
            RectTransform rt = ic.GetComponent<RectTransform>();
            rt.anchoredPosition = new Vector2(rt.anchoredPosition.x +(30+10)*i, rt.anchoredPosition.y);
            ic.transform.SetParent(canvas.transform);
            iconList.Add(ic);
        }
        for (int i = 0; i < iconList.Count; i++)
        {
            iconList[i].SetActive(i < num);
        }
    }

    
}
