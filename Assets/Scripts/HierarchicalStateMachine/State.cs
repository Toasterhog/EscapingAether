using System.Collections.Generic;
using UnityEngine;

public abstract class State : MonoBehaviour
{
    // private Core core;
    private State ActiveChildState;
    private State NextState;
    protected State Parent;

    public virtual State GetInitialState() => null;
    public abstract State[] GetCildStates();
    public abstract void SetCore(Core _core);
    
    public void Init(Core _core, State parent = null)
    {
        SetCore(_core);
        Parent = parent; //?? GetComponentInParent<State>(); // ?
        foreach (State child in GetCildStates())
        {
            if(child == null) Debug.Log("Child State Not Set for " + this.GetType().Name);
            child.Init(_core, this);
        }
    }

    public void Enter()
    {
        Debug.LogWarning(" >> Enter " + this.GetType().Name);
        if(Parent != null) Parent.ActiveChildState = this;
        OnEnter();
        ActiveChildState = GetInitialState();
        ActiveChildState?.Enter();
    }

    public void Exit()
    {
        Debug.LogWarning("<<Exit " + this.GetType().Name);
        ActiveChildState?.Exit();
        ActiveChildState = null;
        OnExit();
        
    }

    public void Process()
    {
        if (NextState != null)
        {
            //Debug.Log(ActiveChildState + " change state to " + NextState );
            ActiveChildState?.Exit();
            ActiveChildState = NextState;
            NextState = null;
            ActiveChildState.Enter();
        }

        OnProcess();
        ActiveChildState?.Process();
    }

    public void ChangeState(State newState)
    {
        NextState = newState; 
    }
    
    //protected virtual void OnInit(){}
    protected virtual void OnEnter(){}
    protected virtual void OnExit(){}
    protected virtual void OnProcess(){ }

    public void ChangeStateVertical(State to)
    {
        State root = this;
        while (root.Parent != null) root = root.Parent;
        State from = root;
        while (from.ActiveChildState != null) from = from.ActiveChildState;
        
        if (from == to || from == null || to == null) Debug.LogError("Invalid state transision from: "+from+" to: "+to);

        State lowestCommonAncestor = null;
        HashSet<State> FromsAncestors = new();
        for(State s = from; s != null; s = s.Parent) FromsAncestors.Add(s);
        for(State s = to; s != null; s = s.Parent)
            if (FromsAncestors.Contains(s))
            {
                lowestCommonAncestor = s;
                break;
            }
        if (lowestCommonAncestor == null)  Debug.LogError("Invalid state transision LCA from: "+from+" to: "+to);
        
        for(State s = from; s != lowestCommonAncestor; s = s.Parent) s.Exit();
        Stack<State> stack = new();
        for(State s = to; s != lowestCommonAncestor; s = s.Parent) stack.Push(s);
        while (stack.Count > 0) stack.Pop().Enter();
    }
    
}