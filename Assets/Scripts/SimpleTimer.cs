using UnityEngine;
using System;


public class SimpleTimer : MonoBehaviour
{
    private float endTime;
    public event Action TimeOutAction;

    void Update()
    {
        if (Time.time > endTime)
        {
            TimeOutAction.Invoke();
            enabled = false;
        }
    }

    public void StartTimer(float duration)
    {
        enabled = true;
        endTime = Time.time + duration;
    }
}
