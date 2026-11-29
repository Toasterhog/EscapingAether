using UnityEngine;

public abstract class PlayerState : State
{
    protected PlayerCore core;
    public override void SetCore(MonoBehaviour _core) => core ??= (PlayerCore)_core;
    //protected float time;
}