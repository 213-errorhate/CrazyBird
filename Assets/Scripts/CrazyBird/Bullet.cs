using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 5.5f;

    public float damage = 10f;

    public GameObject explosionEffect;

    private Vector3 dir;

    public void Init(Vector3 direction) 
    {
        dir = direction;
    }

    void Update()
    {
        transform.position += dir * speed * Time.deltaTime;
        OnRecycle();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if ((gameObject.CompareTag("PlayerBullet") && collision.gameObject.CompareTag("Enemy"))
            || (gameObject.CompareTag("Bullet") && collision.gameObject.CompareTag("Player"))
            || (gameObject.CompareTag("PlayerBullet") && collision.gameObject.CompareTag("Boos")))
        {
            Destroy(gameObject);
            if (explosionEffect != null)
            {
                GameObject explosionEffectPre = Instantiate(explosionEffect);
                explosionEffect.transform.position = transform.position;
            }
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
