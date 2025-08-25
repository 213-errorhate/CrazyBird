using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace CrazyBird 
{
    public class PipelineGenerator : MonoBehaviour
    {
        public GameObject pipline;

        private float createTime = 5f;

        private float minHeight = -1f;

        private float maxHeight = 3f;

        private int maxPipelineNum = 2;

        private Coroutine coroutine;

        private List<Pipeline> piplines = new List<Pipeline>();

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
            for (int i = 0; i < maxPipelineNum; i++)
            {
                CreatePipline();

                yield return new WaitForSeconds(createTime);
            }
        }

        public void Stop()
        {
            foreach (Pipeline newPipline in piplines)
            {
                newPipline.enabled = false;
            }
        }

        private void CreatePipline()
        {
            if (piplines.Count < maxPipelineNum)
            {
                float createHeight = Random.Range(minHeight, maxHeight);
                GameObject newPipeline = Instantiate(pipline, transform.position, transform.rotation, transform);
                newPipeline.transform.position += new Vector3(0, createHeight, 0);
                piplines.Add(newPipeline.GetComponent<Pipeline>());
            }
        }
    }
}