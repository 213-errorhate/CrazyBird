using UnityEngine;

namespace FlyBird 
{
    public class Player : MonoBehaviour
    {

        private float trunSpeed = 20f;
        public float jumpForce = 5.5f;
        private Rigidbody2D rb;
        private Animator anim;
        private Transform playerTransform;

        public delegate void DeathNotify();
        public event DeathNotify OnDeath;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            anim = GetComponentInChildren<Animator>();
            playerTransform = transform;
        }


        void Update()
        {
            switch (HUD.Instance.gameState)
            {
                case HUD.GameState.Ready:
                    {
                        anim.SetBool("isStart", HUD.Instance.gameState == HUD.GameState.Game);
                        rb.velocity = Vector2.zero;
                        break;
                    }
                case HUD.GameState.Game:
                    {
                        if (Input.GetMouseButtonDown(0))
                        {
                            rb.velocity = new Vector2(rb.velocity.x, jumpForce);
                        }

                        if (rb.velocity.y > 0)
                        {
                            playerTransform.rotation = Quaternion.Lerp(playerTransform.rotation, Quaternion.Euler(new Vector3(0, 0, 30)), trunSpeed * Time.deltaTime);
                        }
                        else if (rb.velocity.y < 0)
                        {
                            playerTransform.rotation = Quaternion.Lerp(playerTransform.rotation, Quaternion.Euler(new Vector3(0, 0, -45)), trunSpeed * Time.deltaTime);
                        }
                        anim.enabled = false;
                        break;
                    }
                case HUD.GameState.Over:
                    {
                        anim.enabled = false;
                        break;
                    }
            }
        }

        private void Die()
        {
            if (OnDeath != null)
            {
                OnDeath();
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.gameObject.tag != "Pipelines")
                Die();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            Die();
        }
    }

}