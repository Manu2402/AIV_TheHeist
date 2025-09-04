using UnityEngine;

public class ShootTheTarget : IStrategy
{
    private readonly IEnemyMovement owner;
    private readonly EnemyVisual animator;

    private readonly Transform target;
    private readonly Transform gunTransform;
    private readonly EnemyShooter ownerShooter;

    readonly BehaviourState shootState = BehaviourState.SHOOTING;
    readonly BehaviourState reloadingState = BehaviourState.RELOADING;

    public ShootTheTarget(IEnemyMovement owner, Transform target, Transform gunTransform, EnemyVisual visual, EnemyShooter ownerShooter)
    {
        this.owner = owner;
        this.animator = visual;
        this.target = target;
        this.ownerShooter = ownerShooter;
        this.gunTransform = gunTransform;
    }

    public Node.Status Process(ref BehaviourState currentState)
    {
        if (owner != null)
        {
            owner.StopMovement();

            owner.SetFaceDirection(target);
            animator.SetAnimatorParameter("CanShoot", true);
            Vector3 direction = target.position - gunTransform.position;
            direction.Normalize();
            
            if (ownerShooter.Shoot(gunTransform.position, direction, ownerShooter.WeaponData.TypeOfShoot))
            {
                currentState = reloadingState;
            }
            else
            {
                currentState = shootState;
            }
        }

        return Node.Status.Success;
    }
}