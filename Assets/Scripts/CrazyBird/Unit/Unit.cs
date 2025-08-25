using UnityEngine;

namespace CrazyBird 
{
    public class Unit : MonoBehaviour
    {
        protected Animator anim;
        protected Transform thisTransform;

        public Transform muzzle;
        public GameObject bullet;

        public STATUS status = STATUS.IDLE;
        public float flySpeed = 4.2f;
        public float fireTime = 0.1f;
        protected float Timer;
        protected float health;
        public float maxHealth;
        public float damage;
        public ENEMY_TYPE enemyType = ENEMY_TYPE.NORMAL_ENEMY;

        public delegate void DeathNotify();
        public event DeathNotify OnDeath;

        public float Health 
        {
            set { health = value; }
            get { return health; }
        }

        protected virtual void Init() 
        {
            anim = GetComponentInChildren<Animator>();
            thisTransform = transform;
            Timer = fireTime;
            health = maxHealth;
        }

        protected virtual void Action() 
        {
            switch (GameManager.Instance.gameState)
            {
                case GameManager.GameState.Ready:
                    {
                        status = STATUS.IDLE;
                        break;
                    }
                case GameManager.GameState.Game:
                    {
                        Fly();
                        Timer = Fire(bullet, muzzle, fireTime, Timer);
                        break;
                    }
                case GameManager.GameState.Over:
                    {
                        break;
                    }
            }
        }

        protected virtual void Fly() { }

        protected  virtual void AnimationUpdate()
        {
            anim.applyRootMotion = GameManager.Instance.gameState != GameManager.GameState.Ready;
            anim.SetBool("isFly", status == STATUS.FLY);
            anim.SetBool("isFire", status == STATUS.FIRE);
        }

        protected virtual float Fire(GameObject bullet, Transform mazzleTra, float fireTime, float fireTimer)
        {
            if (status != STATUS.DIE && enemyType != ENEMY_TYPE.HIGHSPEED_ENEMY)
            {
                bool shouldFire = Input.GetButton("Fire1") || enemyType != ENEMY_TYPE.NULL;
                if (shouldFire && fireTimer > fireTime)
                {
                    GameObject newBullet;
                    if (this is Player)
                        newBullet = BulletPool.Instance.GetBullet(BULLET_TYPE.PlayerOrdBullet);
                    else
                        newBullet = BulletPool.Instance.GetBullet(BULLET_TYPE.EnemyOrdBullet);
                    newBullet.transform.position = mazzleTra.transform.position;
                    newBullet.transform.rotation = mazzleTra.transform.rotation;
                    newBullet.GetComponent<Bullet>().Init(this is Player ? Vector3.right : - Vector3.right);
                    fireTimer = 0;
                    status = STATUS.FIRE;
                }
                else status = STATUS.FLY;
                fireTimer += Time.deltaTime;
            }
            return fireTimer;
        }

        protected virtual void Die() 
        {
            if (OnDeath != null)
            {
                OnDeath();
            }
            anim.SetTrigger("isDie");
            status = STATUS.DIE;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.CompareTag("Bullet"))
                health -= collision.GetComponent<Bullet>().damage;
            else if (collision.gameObject.CompareTag("PlayerBullet") && this is Enemy)
                health -= collision.GetComponent<Bullet>().damage;
            else if (collision.gameObject.CompareTag("Enemy") && this is Player)
                health -= collision.GetComponent<Enemy>().damage;
            else if (collision.gameObject.CompareTag("Player") && this is Enemy)
                health -= collision.GetComponent<Player>().damage;
            else if (collision.gameObject.CompareTag("PlayerBullet") && this is Boos)
                health -= collision.GetComponent<Bullet>().damage;
            else if (collision.gameObject.CompareTag("Missile") && this is Player)
                health -= collision.GetComponent<Missile>().damage;

            if (health <= 0 && status != STATUS.DIE) Die(); 
        }
    }
}
