using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class HudIconRow : MonoBehaviour
{
    public GameObject canvas;
    [FormerlySerializedAs("healthIcon")] public GameObject Icon;
    [FormerlySerializedAs("healthIcons")] private GameObject[] IconArray = new  GameObject[0];

    public void SetAmountDisplayed(int num)
    {
        if(IconArray.Length < num)
        {
            Debug.Log("set disp health run more array capacity, num: " + num+ " arr len: "+IconArray.Length);
            IconArray = new GameObject[num];
            for (int i = 0; i < IconArray.Length; i++)
            {
                IconArray[i] = Instantiate(Icon);
                IconArray[i].transform.SetParent(canvas.transform);
                RectTransform rt = IconArray[i].GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(rt.anchoredPosition.x +(30+10)*i, rt.anchoredPosition.y);
            }
        }
        for (int i = 0; i < IconArray.Length; i++)
        {
            IconArray[i].SetActive(i < num);
        }
    }

    
}
