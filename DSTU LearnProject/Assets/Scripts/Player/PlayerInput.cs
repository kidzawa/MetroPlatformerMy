using UnityEngine;

namespace DSTULearn
{
    public class PlayerInput : MonoBehaviour
    {
        public float axisX;
        public bool axisJump;

        public bool InputAttack;
        void Start()
        {
        
        }

        // Update is called once per frame
        void Update()
        {
            axisX = Input.GetAxisRaw("Horizontal");
            axisJump = Input.GetButtonDown("Jump");
            InputAttack = Input.GetMouseButtonDown(0);
        }
    }
}
