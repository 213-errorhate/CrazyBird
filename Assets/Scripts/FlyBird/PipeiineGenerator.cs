using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace FlyBird 
{
    public class PipeiineGenerator : MonoBehaviour
    {
        public GameObject pipline;
        public float CreateTime = 2f;
        private float minHeight = -1f;
        private float maxHeight = 3f;
        private Coroutine coroutine;
        private List<Pipline> piplines = new List<Pipline>();

        public static PipeiineGenerator pipeiineGeneratorInstance;
        private void Start()
        {
            pipeiineGeneratorInstance = this;
        }

        public void StartCreate()
        {
            coroutine = StartCoroutine(CreatePiplines());
        }

        public void StopCreate()
        {
            StopCoroutine(coroutine);
        }

        IEnumerator CreatePiplines()
        {
            for (int i = 0; i < 3; i++)
            {
                CreatePipline();

                yield return new WaitForSeconds(CreateTime);
            }
        }

        public void Stop()
        {
            foreach (Pipline newPipline in piplines)
            {
                newPipline.enabled = false;
            }
        }

        private void CreatePipline()
        {
            if (piplines.Count < 3)
            {
                float createHeight = Random.Range(minHeight, maxHeight);
                GameObject newPipeline = Instantiate(pipline, transform.position, transform.rotation, transform);
                newPipeline.transform.position += new Vector3(0, createHeight, 0);
                piplines.Add(newPipeline.GetComponent<Pipline>());
            }
        }
    }
}