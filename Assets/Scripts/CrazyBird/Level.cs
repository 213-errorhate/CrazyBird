using System.Collections.Generic;
using UnityEngine;


namespace CrazyBird 
{
    public class Level : MonoBehaviour
    {
        public int LevelId;
        public string Name;
        public GameObject boos;
        public Vector3 boosPos = new Vector3(15,0,0);

        private float timeSinceLevelStart;
        private float levelStartTime;


        public List<SpawnRule> Rules = new List<SpawnRule>();
        void Start()
        {
            levelStartTime = Time.realtimeSinceStartup;
            for (int i =0; i < Rules.Count; i++)
            {
                SpawnRule rule = Instantiate(Rules[i]);
            }
        }

        void Update()
        {
            if (GameObject.FindGameObjectWithTag("Boos") || GameManager.Instance.gameState == GameManager.GameState.Over) return;
            timeSinceLevelStart = Time.realtimeSinceStartup - levelStartTime;
            if (timeSinceLevelStart > 60f) 
            {
                GameObject newBoos = Instantiate(boos,boosPos,Quaternion.Euler(Vector3.zero),LevelManager.Instance.transform);
            }
        }
    }
}