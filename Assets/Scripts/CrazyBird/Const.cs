using UnityEngine;

namespace CrazyBird
{
    public enum SIDE
    {
        NORMAL,
        PLAYER,
        ENEMY
    }

    public enum ENEMY_TYPE
    {
        NULL,
        NORMAL_ENEMY,
        JUMPING_ENEMY,
        HIGHSPEED_ENEMY,
        BOOS
    }

    public enum STATUS
    {
        IDLE,
        FLY,
        FIRE,
        DIE
    }

    public enum BOOS_ATTACK_PATTERN
    {
        HOMING_MISSILE,
        HORIZONTAL_SWEEP,
        VERTICAL_SWEEP
    }

    public enum BULLET_TYPE 
    {
        PlayerOrdBullet,
        EnemyOrdBullet,
        BoosOrdBullet,
        Missile,
    }
}

