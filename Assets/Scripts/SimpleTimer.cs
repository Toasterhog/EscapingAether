using UnityEngine;
using System;

public class Timer : MonoBehaviour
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


public class TimerTick : MonoBehaviour
{
    private float timeLeft;
    private float inverseStartTime;
    public event Action TimeOutAction;
    public event Action<float> TickAction;
    
    void Update()
    {
        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0)
        {
            TickAction.Invoke(0f);
            TimeOutAction?.Invoke();
            enabled = false;
        }
        else
        {
            TickAction.Invoke(timeLeft * inverseStartTime);
        }
    }

    public void StartTimer(float duration)
    {
        if (TickAction is not null)
        {
            enabled = true;
            timeLeft = duration;
            inverseStartTime = 1.0f / duration;
        }
        
    }
}