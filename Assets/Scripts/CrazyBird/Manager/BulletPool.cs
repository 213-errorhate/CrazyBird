using CrazyBird;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletPool : MonoSingleton<BulletPool>
{
    [System.Serializable]
    public class PoolConfig
    {
        public BULLET_TYPE bulletType;
        public GameObject prefab;
        public int poolSize = 10;
    }

    public bool isInfiniteGenerator = false;
    public List<PoolConfig> poolConfigs = new List<PoolConfig>();
    public Dictionary<BULLET_TYPE, Queue<GameObject>> pools = new Dictionary<BULLET_TYPE, Queue<GameObject>>();
    public Dictionary<BULLET_TYPE, int> bulletCount = new Dictionary<BULLET_TYPE, int>();
    protected override void OnStart()
    {
        Initialization();
    }

    private void Initialization()
    {
        foreach (PoolConfig config in poolConfigs)
        {
            Queue<GameObject> pool = new Queue<GameObject>();
            for (int i = 0; i < config.poolSize; i++)
            {
                GameObject bullet = Instantiate(config.prefab);
                bullet.transform.parent = transform;
                bullet.SetActive(false);
                pool.Enqueue(bullet);
            }
            pools.Add(config.bulletType, pool);

            foreach (BULLET_TYPE type in Enum.GetValues(typeof(BULLET_TYPE)))
            {
                bulletCount[type] = 0;
            }
        }
    }

    public GameObject GetBullet(BULLET_TYPE type)
    {
        if (!pools.ContainsKey(type)) return null;

        GameObject bullet = null;
        if (pools[type].Count > 0)
        {
            bullet = pools[type].Dequeue();
            bullet.SetActive(true);
        }
        else if (!isInfiniteGenerator)
        {
            bulletCount[type]++;
            PoolConfig config = poolConfigs.Find(c => c.bulletType == type);
            bullet = Instantiate(config.prefab);
            bullet.transform.parent = transform;
        }
        return bullet;
    }

    public void ReturnBullet(BULLET_TYPE type, GameObject bullet)
    {
        if (!pools.ContainsKey(type)) return;

        bullet.SetActive(false);
        pools[type].Enqueue(bullet);
    }
}
