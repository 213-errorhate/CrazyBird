using System.Collections;
using UnityEngine;

namespace CrazyBird 
{
    public class Enemy : Unit
    {
        private float t=0;

        void Start()
        {
            Init();
        }

        void FixedUpdate()
        {
            Action();
            AnimationUpdate();
            OnOutof();
        }

        protected override void Fly() 
        {
            if (status != STATUS.DIE) 
            {
                if (enemyType == ENEMY_TYPE.JUMPING_ENEMY)
                {
                    float sinValue = Mathf.Sin(t);
                    thisTransform.position = new Vector3(thisTransform.position.x + flySpeed * Time.deltaTime, sinValue * EnemyGenerator.minHeight, 0);
                    t += Time.deltaTime;
                }
                else
                {
                    thisTransform.position += new Vector3(flySpeed, 0, 0) * Time.deltaTime;
                }
            }      
        }

        public void ReSetState()
        {
            status = STATUS.IDLE;
            health = maxHealth;
            Timer = fireTime;
            float createHeight = Random.Range(EnemyGenerator.minHeight, EnemyGenerator.maxHeight);
            transform.position = new Vector3(EnemyGenerator.point, createHeight, 0);
        }

        private void OnRecycle()
        {
            if (EnemyPool.Instance != null) 
            {
                ReSetState();
                EnemyPool.Instance.ReturnEnemy(enemyType, gameObject);
                EnemyPool.Instance.enemyCount[enemyType]++;
            } 
            else
            {
                Destroy(gameObject,0.3f);
            }
        }
        private void OnOutof()
        {
            Vector3 screenPos = Camera.main.WorldToViewportPoint(transform.position);
            if (screenPos.x < 0 || screenPos.x > 1 || screenPos.y < 0 || screenPos.y > 1)
            {
                OnRecycle();
            }
        }
    }
}