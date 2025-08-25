using UnityEngine;

namespace CrazyBird 
{
    public class Player : Unit
    {
        void Start()
        {
            Init();
        }


        void FixedUpdate()
        {
            Action();
            AnimationUpdate();
        }

        protected override void Fly() 
        {
            Vector2 flyInput = new Vector2(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"));
            Vector3 dir = new Vector3(flyInput.x, flyInput.y,0).normalized;
            thisTransform.position += dir * flySpeed * Time.deltaTime;
        }
    }
}
