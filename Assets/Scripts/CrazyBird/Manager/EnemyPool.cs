using System;
using System.Collections.Generic;
using UnityEngine;

namespace CrazyBird 
{
    public class EnemyPool : MonoSingleton<EnemyPool>
    {
        [System.Serializable]
        public class PoolConfig 
        {
            public ENEMY_TYPE enemyType;
            public GameObject prefab;
            public int poolSize = 10;
        }

        public bool isInfiniteGenerator = false;
        public List<PoolConfig> poolConfigs = new List<PoolConfig>();
        public Dictionary<ENEMY_TYPE, Queue<GameObject>> pools = new Dictionary<ENEMY_TYPE, Queue<GameObject>>();
        public Dictionary<ENEMY_TYPE, int> enemyCount = new Dictionary<ENEMY_TYPE, int>();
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
                    GameObject enemy = Instantiate(config.prefab);
                    enemy.transform.parent = transform;
                    enemy.SetActive(false);
                    pool.Enqueue(enemy);
                }
                pools.Add(config.enemyType, pool);

                foreach (ENEMY_TYPE type in Enum.GetValues(typeof(ENEMY_TYPE))) 
                {
                    enemyCount[type] = 0;
                }
            }
        }

        public GameObject GetEnemy(ENEMY_TYPE type) 
        {
            if (!pools.ContainsKey(type)) return null;

            GameObject enemy = null;
            if (pools[type].Count > 0)
            {
                enemy = pools[type].Dequeue();
                enemy.SetActive(true);

                Enemy enemyScript = enemy.GetComponent<Enemy>();
                if (enemyScript != null) 
                {
                    enemyScript.Health = enemyScript.maxHealth;
                    enemyScript.status = STATUS.IDLE;
                }
            }
            else if (!isInfiniteGenerator)
            {
                enemyCount[type]++;
                PoolConfig config = poolConfigs.Find(c => c.enemyType == type);
                enemy = Instantiate(config.prefab);
                enemy.transform.parent = transform;  
            }
            return enemy;
        }

        public void ReturnEnemy(ENEMY_TYPE type, GameObject enemy) 
        {
            if (!pools.ContainsKey(type)) return;

            Enemy enemyScript = enemy.GetComponent<Enemy>();
            if (enemyScript != null) enemyScript.ReSetState();

            enemy.SetActive(false);
            pools[type].Enqueue(enemy);
        }

    }

}