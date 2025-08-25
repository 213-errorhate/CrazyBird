using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionEffect : MonoBehaviour
{
    public float period = 0.1f;
    void Start()
    {
        Destroy(gameObject,period);
    }
}
