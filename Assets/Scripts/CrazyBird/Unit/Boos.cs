using System.Collections;
using UnityEngine;


namespace CrazyBird 
{
    public class Boos : Unit
    {
        private float idleDistance = 3.3f;

        protected GameObject horsweepBulletPrefab;
        public Transform horsweepBulletLaunchPoint;
        public Transform battery;
        public GameObject versweepBullet;

        public float minAttackCooldown = 15f;
        public float maxAttackCooldown = 20f;
        public float batteryFireTime = 2f;
        private float bulletScaleMultiplier = 3f;

        private Coroutine attackCoroutine;
        private Coroutine batteryFireCoroutine;
        private BossAnimationEvent BossAnimationEvent;
        protected BOOS_ATTACK_PATTERN currentAttack;

        void Start()
        {
            Init();
        }

        protected override void Init()
        {
            base.Init();
            BossAnimationEvent = GetComponentInChildren<BossAnimationEvent>();
            if (BossAnimationEvent != null) BossAnimationEvent.OnLaunchMissile += LaunchHomingMissile;
            OnDeath += () =>
            {
                GameManager.Instance.gameState = GameManager.GameState.Over;
                HUD.Instance.GameOverUI();
                GameManager.Instance.ScorePlus(20);
                StopAttack();
                Destroy(gameObject); ;
            };
            if (horsweepBulletPrefab == null && bullet != null)
                horsweepBulletPrefab = bullet;
            
        }

        public void StartAttack()
        {
            if (attackCoroutine != null) return;
            status = STATUS.FLY;
            attackCoroutine = StartCoroutine(AttackSequence());
        }

        public void StopAttack()
        {
            if (attackCoroutine != null) StopCoroutine(attackCoroutine);
            if (batteryFireCoroutine != null) StopCoroutine(batteryFireCoroutine);
            attackCoroutine = null;
        }

        private IEnumerator AttackSequence()
        {
            batteryFireCoroutine = StartCoroutine(BarbetteFire());
            yield return StartCoroutine(AttackCycle());
        }


        private IEnumerator AttackCycle()
        {
            while (true)
            {
                currentAttack = BOOS_ATTACK_PATTERN.HOMING_MISSILE;
                status = STATUS.FIRE;
                yield return new WaitForSeconds(Random.Range(minAttackCooldown, maxAttackCooldown));
            }
        }

        IEnumerator BarbetteFire() 
        {
            Vector3 dir = Vector3.zero;
            while (true) 
            {
                if (GameManager.Instance.player != null) 
                    dir = (GameManager.Instance.player.transform.position - horsweepBulletLaunchPoint.position).normalized;
                battery.rotation = Quaternion.FromToRotation(Vector3.left, dir);
                GameObject newBullet = BulletPool.Instance.GetBullet(BULLET_TYPE.BoosOrdBullet);
                newBullet.transform.position = horsweepBulletLaunchPoint.position;
                newBullet.transform.rotation = horsweepBulletLaunchPoint.rotation;
                newBullet.transform.localScale = Vector3.one * bulletScaleMultiplier;
                newBullet.transform.rotation = Quaternion.FromToRotation(Vector3.left, dir);
                Bullet bulletSpr = newBullet.GetComponent<Bullet>();
                bulletSpr.Init(dir);
                yield return new WaitForSeconds(batteryFireTime);
            }
        }


        private void FixedUpdate()
        {
            Action();
            AnimationUpdate();
        }

        protected override void Action()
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
                        if (GameManager.Instance.player == null) return;
                        Vector3 dir = (GameManager.Instance.player.transform.position - battery.position).normalized;
                        battery.rotation = Quaternion.FromToRotation(Vector3.left, dir);
                        Fly();
                        break;
                    }
                case GameManager.GameState.Over:
                    {
                        break;
                    }
            }
        }

        protected override void Fly()
        {
            if (transform.position.x > idleDistance)
            {
                transform.position += Vector3.right * flySpeed * Time.deltaTime;
                status = STATUS.FLY;
            }
            else if(attackCoroutine == null)
            {
                StartAttack();
            }
        }

        protected override void AnimationUpdate()
        {
            anim.SetBool("isFire", status == STATUS.FIRE);
            anim.SetFloat("attackPattern", (int)currentAttack);
        }

        private void LaunchHomingMissile()
        {
            status = STATUS.FLY;
        }
    }
}
