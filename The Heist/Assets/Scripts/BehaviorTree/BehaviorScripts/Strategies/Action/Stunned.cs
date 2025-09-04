using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Stunned : IStrategy
{
    private IEnemyMovement owner;
    BehaviourState state = BehaviourState.STUNNED;

    private EnemyVisual animator;

    public Stunned(EnemyVisual visual, IEnemyMovement owner = null) 
    {
        if (owner != null)
            this.owner = owner;
        this.animator = visual;
    }

    public Node.Status Process(ref BehaviourState currentState)
    {
        if (currentState == BehaviourState.STUNNED) return Node.Status.Success;

        currentState = state;
        if (owner != null)
        {
            owner.StopMovement();
            //animator.SetBool("Stunned", true);
            animator.SetAnimatorParameter("Stunned", true);

        }
        Debug.Log("Stunned"); 

        return Node.Status.Success;
    }

}
