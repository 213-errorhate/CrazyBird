using UnityEngine;

namespace CrazyBird 
{
    public class SpawnRule : MonoBehaviour
    {
        public Unit Moster;
        public float InitTime;
        public float Period;
        public int MaxNum;

        public float Hp;
        public float Attack;

        private float timeSinceLevelStart;
        private float levelStartTime;

        private float timer;

        void Start()
        {
            levelStartTime = Time.realtimeSinceStartup;
        }

        void Update()
        {
            if (EnemyPool.Instance.enemyCount[Moster.enemyType] > MaxNum) return;
            timeSinceLevelStart =  Time.realtimeSinceStartup - levelStartTime;
            if (timeSinceLevelStart > InitTime) 
            {
                if (timer >= Period) 
                {
                    if (Moster.enemyType != ENEMY_TYPE.NULL) EnemyGenerator.Instance.CreateEnemy(Moster.enemyType);
                    timer = 0;
                }
                timer += Time.deltaTime;
            }
        }
    }
}