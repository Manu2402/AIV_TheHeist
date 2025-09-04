using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class StrategyAction : IStrategy
{
    public abstract Node.Status Process(ref BehaviourState currentState);
}