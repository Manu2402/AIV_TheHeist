using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BehaviorTreeSniper : MonoBehaviour
{
    #region PrivateAttributes

    private BehaviourTree tree;

    private IEnemyMovement ownerMovement;
    private EnemyShooter ownerShooter;
    private WaveManager waveMenager;
    private GameObject player;

    private SpotMenager spotMenager;
    private bool isDead;
    private Spot spot;
    
    #endregion

    #region SerializeField
    
    [SerializeField] private EnemyVisual enemyVisual;
    [SerializeField] private List<Spot> spots;
    [SerializeField] float maxDistanceToShoot = 20;
    [SerializeField] float speed = 5;
    [SerializeField] Transform gunTransform;

    [SerializeField] private bool isStunned;

    #endregion

    #region Properties
    
    public bool IsStunned { get { return isStunned; } set { isStunned = value; } }
    public List<Spot> Spots { get { return spots; } set { spots = value; } }
    
    #endregion

    #region Mono

    private void Start()
    {
        ownerMovement = GetComponent<EnemyComponent>().GetEnemyMovement();
        ownerShooter = GetComponent<EnemyShooter>();

        waveMenager = GameObject.FindObjectOfType<WaveManager>();

        spotMenager = GameObject.Find("SpotManager").GetComponent<SpotMenager>();

        Spots = spotMenager.Spots;
        spot = GetSpot();

        player = GameObject.Find("Player");
        tree = new BehaviourTree("Sniper");

        Sequence MoveToSpot = new Sequence("MoveToSpot");

        MoveToSpot.AddChild(new Leaf("CanMoveToSpot", new Condition(CanMoveToSpot)));
        MoveToSpot.AddChild(new Leaf("MoveToSpot", new FollowTarget(ownerMovement, spot.SpotPosition(), speed, enemyVisual, false), behaviorTree: tree));

        Sequence stunned = new Sequence("Stunned");
        stunned.AddChild(new Leaf("CanStun?", new Condition(() => CanStun())));
        stunned.AddChild(new Leaf("Stunned", new Stunned(enemyVisual, ownerMovement), behaviorTree: tree));

        Sequence Shoot = new Sequence("ShootPlayer");
        Shoot.AddChild(new Leaf("CanShoot?", new CanShootTheTarget(transform, player.transform, maxDistanceToShoot, 0)));
        Shoot.AddChild(new Leaf("Shoot", new ShootTheTarget(ownerMovement, player.transform, gunTransform, enemyVisual, ownerShooter), behaviorTree: tree));

        Sequence Crouch = new Sequence("Crouch");
        Crouch.AddChild(new Leaf("Crouch", new Crouch(ownerMovement, enemyVisual), behaviorTree: tree));

        Selector selector = new Selector("Selector");

        selector.AddChild(stunned);
        selector.AddChild(MoveToSpot);
        selector.AddChild(Shoot);
        selector.AddChild(Crouch);

        tree.AddChild(selector);
    }
    
    private void FixedUpdate()
    {
        if (isDead) return;
        tree.Process();
    }
    
    #endregion

    #region PrivateMethods
    
    private Spot GetSpot()
    {
        foreach (var spot in spots)
        {
            if (spot.IsFree)
            {
                spot.IsFree = false;
                return spot;
            }

        }
        return null;
    }
    
    #endregion

    #region Condition
    
    private bool CanMoveToSpot()
    {
        float dist = Vector3.Distance(transform.position, spot.transform.position);
        
        if (dist <= 5)
        {
            return false;
        }
        
        return true;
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
        ownerMovement.Die();
        waveMenager.EnemyDied();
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
