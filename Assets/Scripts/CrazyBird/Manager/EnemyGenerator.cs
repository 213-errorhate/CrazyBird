using UnityEngine;

namespace CrazyBird 
{
    public class EnemyGenerator : MonoBehaviour
    {
        public const float minHeight = -2.8f;
        public const float maxHeight = 4.5f;
        public const float point = 8.5f;

        public static EnemyGenerator Instance;
        private void Awake()
        {
            Instance = this;
        }


        public void CreateEnemy(ENEMY_TYPE type)
        {
            if (GameManager.Instance.gameState == GameManager.GameState.Game) 
            {
                GameObject enemy = EnemyPool.Instance.GetEnemy(type);
                if (enemy == null) return;

                float createHeight = Random.Range(minHeight, maxHeight);
                enemy.transform.position = transform.position + new Vector3(0, createHeight, 0);
                enemy.SetActive(true);

                Enemy enemyScript = enemy.GetComponent<Enemy>();
                if (enemyScript != null) enemyScript.OnDeath += () =>
                {
                    switch (type) 
                    {
                        case ENEMY_TYPE.NORMAL_ENEMY:
                            GameManager.Instance.ScorePlus(1);
                            break;
                        case ENEMY_TYPE.JUMPING_ENEMY:
                            GameManager.Instance.ScorePlus(2);
                            break;
                        case ENEMY_TYPE.HIGHSPEED_ENEMY:
                            GameManager.Instance.ScorePlus(3);
                            break;
                    }
                    enemyScript.ReSetState();
                    EnemyPool.Instance.ReturnEnemy(type, enemy);
                };
            }
        }
    }
}