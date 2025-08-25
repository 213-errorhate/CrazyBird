using UnityEngine;

namespace FlyBird 
{
    public class Pipline : MonoBehaviour
    {
        public float speed = 1.8f;
        private Transform pipTransform;
        private float minHeight = -1f;
        private float maxHeight = 3f;
        private float t = 0;
        void Start()
        {
            pipTransform = transform;
        }

        private void Init()
        {
            float createHeight = Random.Range(minHeight, maxHeight);
            transform.position = new Vector3(PipeiineGenerator.pipeiineGeneratorInstance.transform.position.x, PipeiineGenerator.pipeiineGeneratorInstance.transform.position.y + createHeight, 0);
        }

        void Update()
        {
            if (t > 6f)
            {
                Init();
                t = 0;
            }
            t += Time.deltaTime;
            pipTransform.position -= new Vector3(speed * Time.deltaTime, 0, 0);
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            if (HUD.Instance.gameState != HUD.GameState.Over && collision.gameObject.tag == "Player")
            {
                HUD.Instance.ScorePlus(1);
            }
        }
    }
}
