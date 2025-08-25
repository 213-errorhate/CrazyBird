using CrazyBird;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAnimationEvent : MonoBehaviour
{
    public Action OnLaunchMissile;

    public GameObject missile;
    public Transform missileLaunchPoint;
    public void LaunchHomingMissile()
    {
        GameObject newMissile = BulletPool.Instance.GetBullet(BULLET_TYPE.Missile);
        newMissile.transform.position = missileLaunchPoint.position; ;
        newMissile.transform.rotation = missileLaunchPoint.rotation;
    }
}
