using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaveMenager : MonoBehaviour
{
    private static WaveMenager instance;
    public static WaveMenager Get()
    {
        if (instance != null) return instance;
        instance = GameObject.FindObjectOfType<WaveMenager>();
        return instance;
    }

    [SerializeField]
    private WaveData waveData;

    [SerializeField]
    private List<Spawner> spawners;

    [SerializeField]
    private ChangeScene changeScene;    
    [SerializeField]
    private int rewardMoney;

    private int counter;
    private int counterEnemiesDied;

    private bool poolEnemySpawned;
    private bool poolEnemiesDied;

    private int totalEnemies;

    private bool bIsLevelEnd;
    public int RewardMoney
    {
        get { return rewardMoney; }
    }
    
    #region Mono
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(instance);
            return;
        }
        instance = this;
    }

    private void Start()
    {
        if (instance != this) return;

        foreach (var spawner in spawners)
        {
            totalEnemies += spawner.GetComponent<Spawner>().Enemies.PoolNumber;
        }
        Debug.Log(("totalEnemies: " + totalEnemies));
    }

    private void FixedUpdate()
    {
        if (bIsLevelEnd) return;
        if (LevelEnd())
        {
            bIsLevelEnd = true;
            StartCoroutine(WinCorutine());
        }
    }
    #endregion
  
    private IEnumerator WinCorutine()
    {
        GlobalEventManager.CastEvent(GlobalEventIndex.WinLoseLevel, GlobalEventArgsFactory.WinLoseLevelFactory(true, rewardMoney));
        yield return new WaitForSeconds(6);
        changeScene.ChangeSceneStarter = true;
    }

    public void CountSpawn()
    {
        counter++;
        if (counter >= totalEnemies)
        {
            foreach (var spawner in spawners)
            {
                spawner.CanSpawns = false;
            }
            poolEnemySpawned = true;
            
        }
    }

    public void EnemyDied()
    {
        counterEnemiesDied++;
        Debug.Log("CounterED: " + counterEnemiesDied);
        if (counterEnemiesDied >= totalEnemies) poolEnemiesDied = true; //waveData.Counter) poolEnemiesDied = true;
    }

    public bool LevelEnd()
    {
        return poolEnemySpawned && poolEnemiesDied;
    }
}
