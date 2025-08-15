using System.Collections.Generic;
using UnityEngine;

public abstract class  GameManager 
{
    public Dictionary<EventType, GameEvent> events = new();
    public abstract void Init();
}