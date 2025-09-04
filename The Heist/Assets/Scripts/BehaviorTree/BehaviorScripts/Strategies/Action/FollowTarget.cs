using UnityEngine;

public class FollowTarget : IStrategy
{
    private IEnemyMovement owner;


    private Vector3 target;
    private Transform targetTransform;
    private float speed;
    private float scatterRadius = 1;
    private EnemyVisual animator;

    BehaviourState state = BehaviourState.MOVING;

    private bool everyframe = false;

    public FollowTarget(IEnemyMovement owner, Vector3 target, float speed, EnemyVisual visual, bool everyFrame)
    {
        this.owner = owner;
        this.target = target;
        this.speed = speed;
        this.animator = visual;
        this.everyframe = everyFrame;
    }
    public FollowTarget(IEnemyMovement owner, Transform target, float speed, EnemyVisual visual, bool everyFrame)
    {
        this.owner = owner;
        this.targetTransform = target;
        this.speed = speed;
        this.animator = visual;
        this.everyframe = everyFrame;
    }


    public Node.Status Process(ref BehaviourState currentState)
    {
        if (!everyframe)
        {
            if (currentState == BehaviourState.MOVING) return Node.Status.Success;
        }

        //if (owner != null)
        // {
        if (target != Vector3.zero)
        {
            owner.MoveToTarget(target, speed);
        }
        else
        {
            //Vector3 randomOffset = Random.insideUnitCircle * scatterRadius;
            owner.MoveToTarget(targetTransform.position, speed);// + randomOffset, speed);
        }
        //if(animator) 
        //animator.SetBool("CanShoot", false);
        animator.SetAnimatorParameter("CanShoot", false);
        currentState = state;
        // }

        //Debug.Log("FollowPlayer");
        return Node.Status.Success;
    }

}
