using UnityEngine;

public class EnemyComponent : MonoBehaviour, IDamageble
{
    #region PriviteAttributes

    private IEnemyMovement movementComponent;

    [SerializeField] private EnemyMovementType movementType;
    [SerializeField] private EnemyShooter shooterComponent;
    [SerializeField] private HealthModule healthModule;

    #endregion

    #region Properties

    public IEnemyMovement GetEnemyMovement()
    {
        return movementComponent;
    }

    public EnemyShooter GetEnemyShooter()
    {
        return shooterComponent;
    }

    #endregion

    #region PrivateMethods

    private void CreateEnemyMovement()
    {
        switch (movementType)
        {
            case EnemyMovementType.Ground:
                movementComponent = gameObject.AddComponent<GroundMovement>();
                break;
        }
    }

    #endregion

    #region Mono

    private void Awake()
    {
        CreateEnemyMovement();
        healthModule.Reset();
    }

    #endregion

    #region Interface IDamageble

    public void TakeDamage(DamageContainer damage)
    {
        InternalTakeDamage(damage);
#if DEBUG
        Debug.Log("EnemyHealth: " + healthModule.CurrentHP);
#endif
    }

    #endregion

    #region HealthModule

    private void InternalTakeDamage(DamageContainer damage)
    {
        healthModule.TakeDamage(damage);

        if (healthModule.IsDead == false) return;

        movementComponent.Die();

        Rigidbody body = gameObject.GetComponent<Rigidbody>();
        body.useGravity = false;
        foreach (var collider in gameObject.GetComponents<Collider>())
        {
            collider.enabled = false;
        }
    }

    #endregion
}