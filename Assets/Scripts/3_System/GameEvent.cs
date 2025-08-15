using UnityEngine.Events;

public abstract class GameEvent
{
    public UnityAction evt;

    protected abstract bool Condition();

    public void ExecuteEvent()
    {
        if (Condition())
            Execute();
    }

    protected void Execute() => evt?.Invoke();
}
