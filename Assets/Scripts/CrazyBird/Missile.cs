using UnityEngine;

namespace CrazyBird 
{
    public class Missile : MonoBehaviour
    {
        private Player target;

        private Transform thisTransform;

        public float speed = 6.5f;

        public float rotateSpeed = 200f;

        public float damage = 20f;

        private Rigidbody2D rb;

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
            thisTransform = transform;
            target = GameManager.Instance.player;
        }

        void FixedUpdate()
        {
            if (target == null) return;
            Vector3 dir = (target.transform.position - thisTransform.position).normalized;

            float rotateAmount = Vector3.Cross(dir, -thisTransform.right).z;
            rb.angularVelocity = -rotateAmount * rotateSpeed;

            rb.velocity = -thisTransform.right * speed;

            OnRecycle();
        }

        void OnTriggerEnter2D(Collider2D collision)
        {
            if (collision.CompareTag("Player"))
            {
                Destroy(gameObject);
            }
        }

        private void OnRecycle()
        {
            Vector3 screenPos = Camera.main.WorldToViewportPoint(transform.position);
            if (screenPos.x < 0 || screenPos.x > 1 || screenPos.y < 0 || screenPos.y > 1)
            {
                Destroy(gameObject);
            }
        }
    }
}
