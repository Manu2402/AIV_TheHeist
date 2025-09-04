using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Crouch : IStrategy
{
    private IEnemyMovement owner;
    BehaviourState state = BehaviourState.IDLE;

    private EnemyVisual animator;

    public Crouch(IEnemyMovement owner, EnemyVisual visual) 
    {
        if (owner != null)
            this.owner = owner;

        this.animator = visual;
    }

    public Node.Status Process(ref BehaviourState currentState)
    {
        if (currentState == BehaviourState.IDLE) return Node.Status.Success;

        currentState = state;
        if (owner != null) owner.StopMovement();
        animator.SetAnimatorParameter("CanShoot", false);
        animator.SetAnimatorParameter("Crouch");

        return Node.Status.Success;
    }

}
