using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Hud : MonoBehaviour
{
    public GameObject healthIcon;
    public GameObject canvas;
    public GameObject[] healthIcons = new  GameObject[0];
    public TextMeshPro cogText;

    public void SetDisplayedHealth(int num)
    {
        if(healthIcons.Length < num)
        {
            healthIcons = new GameObject[num];
            for (int i = 0; i < healthIcons.Length; i++)
            {
                healthIcons[i] = Instantiate(healthIcon);
                RectTransform rt = healthIcons[i].GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(rt.anchoredPosition.x +(30+10)*i , rt.anchoredPosition.y);
                healthIcons[i].transform.SetParent(canvas.transform);
            }
        }
        for (int i = 0; i < healthIcons.Length; i++)
        {
            healthIcons[i].SetActive(i < num);
        }
    }

    public void SetDisplayedCogs(int num)
    {
        cogText.text = "Cogs: " + num.ToString();
    }
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
