using UnityEngine;
using System;
using System.Collections;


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

    public static IEnumerator Count(float duration, Action endAction)
    {
        float endTime = Time.time + duration;

        while (Time.time < endTime)
        {
            yield return null;
        }
        endAction.Invoke();
        
    }
    //bättre att bara ha timerklassen och komposition  som det har varit än att  byta till enumerator. eller att timerklassen har en enumerator.
    public static IEnumerator CountProcess(float duration, Action processAction, Action endAction )
    {
        float endTime = Time.time + duration;

        while (Time.time < endTime)
        {
            processAction();
            yield return null;
        }
        endAction?.Invoke();
    }

    public static void StartCoroutineTimer(float duration, Action endAction = null, Action processAction = null)
    {
        if (endAction is null && processAction is null) return;
        if (processAction is not null && endAction is not null)
        {
            IEnumerator emtr = CountProcess(duration, processAction, endAction);
            StopCoroutine(emtr);
        }
    }
    
}
