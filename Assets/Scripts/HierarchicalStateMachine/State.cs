using System.Collections.Generic;
using UnityEngine;

public abstract class State : MonoBehaviour
{
    private State ActiveChildState;
    private State NextState;
    protected State Parent;

    public virtual State GetInitialState() => null;
    public virtual State[] GetCildStates() => new State[0];
    public abstract void SetContext(MonoBehaviour context);
    
    public void Init(MonoBehaviour context, State parent = null)
    {
        SetContext(context);
        Parent = parent; 
        foreach (State child in GetCildStates())
        {
            child.Init(context, this);
        }
    }

    public void Enter()
    {
        //Debug.LogWarning("              >>Enter " + this.GetType().Name);
        if(Parent != null) Parent.ActiveChildState = this;
        OnEnter();
        //ActiveChildState ??= GetInitialState();
        //ActiveChildState?.Enter();
    }

    public void Exit()
    {
        //Debug.LogWarning("<<Exit " + this.GetType().Name);
        //ActiveChildState?.Exit();
        //ActiveChildState = null; behövs ej
        NextState = null; //kanske onädig
        if (Parent.ActiveChildState == this) Parent.ActiveChildState = null; //null ref error för root med det ok
        else Debug.LogError("state exit(), parent.activechild not set to me, weird!");
        OnExit();
        
    }

    public void Process()
    {
        OnProcess();
        ActiveChildState?.Process();
    }

    public void Transition()
    {
        if(NextState != null)
        {
            ChangeStateVertical(NextState);
            NextState = null;
        }
        else ActiveChildState?.Transition();
    }
    public void ChangeState(State newState)
    {
        //Debug.Log("ChangeState() " + newState.GetType().Name);
        NextState = newState; 
    }
    
    //protected virtual void OnInit(){}
    protected virtual void OnEnter(){}
    protected virtual void OnExit(){}
    protected virtual void OnProcess(){ }

    private void ChangeStateVertical(State to)
    {
        //Debug.Log("Vertical to: "+to.GetType().Name);
        
        State root = this;
        while (root.Parent != null) root = root.Parent;
        State from = root;
        while (from.ActiveChildState != null) from = from.ActiveChildState;
        while (to.GetInitialState() != null) to = to.GetInitialState(); //ny
        
        if (from == to || from == null || to == null)
        {
            if (from == to && from.Parent == null) return; //använder bara ett state vilket är fine (goomba)
            Debug.LogWarning("Strange state transision detected from: " + from + " to: " + to);
            return;
        }

        State lowestCommonAncestor = null;
        HashSet<State> FromsAncestors = new();
        for(State s = from; s != null; s = s.Parent) FromsAncestors.Add(s);
        for(State s = to; s != null; s = s.Parent)
            if (FromsAncestors.Contains(s))
            {
                lowestCommonAncestor = s;
                break;
            }
        if (lowestCommonAncestor == null)
        {
            Debug.LogWarning("Strange state transision detected LCA from: " + from + " to: " + to);
            return;
        }
        
        for(State s = from; s != lowestCommonAncestor; s = s.Parent)
        {
            s.Exit();
            s.ActiveChildState = null;
        }
        Stack<State> stack = new();
        for(State s = to; s != lowestCommonAncestor; s = s.Parent) stack.Push(s);
        while (stack.Count > 0) stack.Pop().Enter();
    }
    
}