using UnityEngine;
using System;
using System.Collections;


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

    // public static IEnumerator Count(float duration, Action endAction)
    // {
    //     float endTime = Time.time + duration;
    //
    //     while (Time.time < endTime)
    //     {
    //         yield return null;
    //     }
    //     endAction.Invoke();
    //     
    // }
    // //bättre att bara ha timerklassen och komposition  som det har varit än att  byta till enumerator. eller att timerklassen har en enumerator.
    // public static IEnumerator CountProcess(float duration, Action processAction, Action endAction )
    // {
    //     float endTime = Time.time + duration;
    //
    //     while (Time.time < endTime)
    //     {
    //         processAction();
    //         yield return null;
    //     }
    //     endAction?.Invoke();
    // }
    //
    // public static void StartCoroutineTimer(float duration, Action endAction = null, Action processAction = null)
    // {
    //     if (endAction is null && processAction is null) return;
    //     if (processAction is not null && endAction is not null)
    //     {
    //         IEnumerator emtr = CountProcess(duration, processAction, endAction);
    //         StopCoroutine(emtr);
    //     }
    // }
    
}

// public class Timer : MonoBehaviour
// {
//     private float endTime;
//     public event Action TimeOutAction;
//     public event Action TickAction;
//
//     private Action processFunc;
//
//     void Update()
//     {
//         processFunc();
//     }
//
//     void ProcessBackgroundTimer()
//     {
//         if (Time.time > endTime)
//         {
//             TimeOutAction.Invoke();
//             enabled = false;
//         }
//     }
//     void ProcessTickTimer()
//     {
//         if (Time.time > endTime)
//         {
//             TimeOutAction?.Invoke();
//             enabled = false;
//         }
//         else
//         {
//             TickAction.Invoke();
//         }
//     }
//
//     public void StartTimer(float duration)
//     {
//         if (TickAction is not null)
//         {
//             enabled = true;
//             endTime = Time.time + duration;
//             processFunc = ProcessTickTimer;
//         }
//         else if (TimeOutAction is not null)
//         {
//             enabled = true;
//             endTime = Time.time + duration;
//             processFunc = ProcessBackgroundTimer;
//         }
//         else Debug.Log("No Action in starting timer!");
//     }
// }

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