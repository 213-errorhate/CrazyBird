using UnityEngine;

namespace CrazyBird 
{
    public class Pipeline : MonoBehaviour
    {
        public float speed = 1.8f;
        private float minHeight = -1f;
        private float maxHeight = 3f;
        private float t = 0;
        private float initTimer = 9f;
        private Vector3 initialPosition;
        void Start()
        {
            initialPosition = transform.position;
        }

        private void Init()
        {
            float createHeight = Random.Range(minHeight, maxHeight);
            transform.position = new Vector3(initialPosition.x, initialPosition.z + createHeight, -0.04f);
        }

        void Update()
        {
            if (t > initTimer)
            {
                Init();
                t = 0;
            }
            t += Time.deltaTime;
            transform.position -= new Vector3(speed * Time.deltaTime, 0, 0);
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (GameManager.Instance.gameState != GameManager.GameState.Over && collision.gameObject.tag == "Player")
            {
                GameManager.Instance.ScorePlus(1);
            }
        }
    }
}
