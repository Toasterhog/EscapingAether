using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class AnimatorEventBabysitteridk : MonoBehaviour
{
    public UnityEvent unityEvent;
    public void InvokeEvent()
    {
        unityEvent.Invoke();
    }
    public List<UnityEvent> unityEventList;
    
    public void InvokeEventNumberd(int num)
    {
        unityEventList[num]?.Invoke();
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
