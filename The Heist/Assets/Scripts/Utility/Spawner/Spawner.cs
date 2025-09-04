using System;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    [SerializeField] private float spawnRate = 2f;
    [SerializeField] private PoolData enemies;
    [SerializeField] private bool canSpawn = true;

    [Header("Snipers Only")] 
    [SerializeField] private List<Spot> covers;

    public bool CanSpawns
    {
        get { return canSpawn; }
        set { canSpawn = value; }
    }

    public PoolData Enemies
    {
        get { return enemies; }
    }

    private bool spawn;
    private float CD;
    private GameObject currentEnemy;

    public float SpawnRate
    {
        get { return spawnRate; }
        set { spawnRate = value; }
    }

    private void Start()
    {
        spawn = true;
        CD = spawnRate;
    }

    private void SpawnerMethod()
    {
        if (canSpawn)
        {
            if (spawn)
            {
                currentEnemy = Pooler.Istance.GetPooledObject(enemies);
                if (currentEnemy != null)
                {
                    currentEnemy.transform.position = transform.position;
                    currentEnemy.SetActive(true);
                    WaveManager.Get().CountSpawn();
                }

                CD = spawnRate;
            }
        }
    }

    private void Update()
    {
        if (CD > 0)
        {
            CD -= Time.deltaTime;
            if (CD <= 0)
            {
                SpawnerMethod();
            }
        }
    }
}