using UnityEngine;

namespace DSTULearn
{
    public class PlayerInput : MonoBehaviour
    {
        public float axisX;
        public bool axisJump;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            axisX = Input.GetAxisRaw("Horizontal");
            axisJump = Input.GetButtonDown("Jump");
        }
    }
}
