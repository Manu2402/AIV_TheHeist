using System.Collections;
using UnityEngine;

public class BehaviorTreePoliceOfficer : MonoBehaviour
{
    #region PrivateAttributes
    
    private BehaviourTree tree;

    private IEnemyMovement ownerMovement;
    private EnemyShooter ownerShooter;
    private WaveManager waveMenager;
    private GameObject player;

    private bool isDead;
    private bool isStunned;
    
    #endregion

    #region SerializeField

    [SerializeField] private EnemyVisual enemyVisual;
    [SerializeField] float maxDistanceToShoot = 20;
    [SerializeField] float minDistanceToFollow = 3f;
    [SerializeField] float speed = 5;
    [SerializeField] Transform gunTransform;
    
    #endregion

    #region Properties
    
    public bool IsStunned { get { return isStunned; } set { isStunned = value; } }
    
    #endregion

    #region Mono

    private void Awake()
    {
        maxDistanceToShoot = Random.Range(8f, 16f);
    }

    void Start()
    {
        ownerMovement = GetComponent<EnemyComponent>().GetEnemyMovement();
        ownerShooter = GetComponent<EnemyShooter>();

        waveMenager = GameObject.FindObjectOfType<WaveManager>();

        player = GameObject.Find("Player");

        tree = new BehaviourTree("PoliceOfficer");

        var selector = new Selector("Idle||Follow");

        Sequence stunned = new Sequence("Stunned");
        stunned.AddChild(new Leaf("CanStun?", new Condition(() => CanStun())));
        stunned.AddChild(new Leaf("Stunned", new Stunned(enemyVisual, ownerMovement), behaviorTree: tree));

        Sequence Shoot = new Sequence("ShootPlayer");
        Shoot.AddChild(new Leaf("CanShoot?", new CanShootTheTarget(transform, player.transform, maxDistanceToShoot, minDistanceToFollow)));
        Shoot.AddChild(new Leaf("Shoot", new ShootTheTarget(ownerMovement, player.transform, gunTransform, enemyVisual, ownerShooter), behaviorTree: tree));

        Sequence Follow = new Sequence("FollowPlayer");
        Follow.AddChild(new Leaf("CanFollow?", new Condition(() => CanFollow())));
        Follow.AddChild(new Leaf("Follow", new FollowTarget(ownerMovement, player.transform, speed, enemyVisual, true), behaviorTree: tree));

        selector.AddChild(stunned);
        selector.AddChild(Shoot);
        selector.AddChild(Follow);

        tree.AddChild(selector);
    }

    private void FixedUpdate()
    {
        if (isDead) return;
        tree.Process();
    }

    #endregion

    #region Condition
    
    bool CanFollow()
    {
        if (tree.currentState == BehaviourState.RELOADING || tree.currentState == BehaviourState.IDLE) return false;

        float distance = Vector3.Distance(transform.position, player.transform.position);
        return (distance > maxDistanceToShoot && distance >= minDistanceToFollow);
    }

    bool CanStun()
    {
        if (isStunned) return true;
        if (tree.currentState == BehaviourState.STUNNED) enemyVisual.SetAnimatorParameter("Stunned", false);

        return false;
    }
    
    #endregion

    #region AnimationEvent
    
    public void EndAnimationReload(string empty)
    {
        tree.currentState = BehaviourState.END;
    }

    public void onDeath(string empty)
    {
        if (isDead) return;
        isDead = true;
        waveMenager.EnemyDied();
        ownerMovement.Die();
    }
    
    #endregion

    #region Coroutine
    
    public void StartStunCoroutine(float time)
    {
        StartCoroutine(EnemyStunned(time));
    }
    
    IEnumerator EnemyStunned(float time)
    {
        IsStunned = true;
        yield return new WaitForSeconds(time);
        IsStunned = false;
    }
    
    #endregion
}
