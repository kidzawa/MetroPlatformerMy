using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;


namespace DSTULearn
{
    public class Player : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float _walkSpeed = 6f;

        [Header("Jump Setting")]
        [SerializeField] private float _jumpForce = 9f;
        [SerializeField] private float _jumpTimeTotal = 0.15f;
        [SerializeField] private LayerMask _layerMaskJump;
        [SerializeField] private float inputBufferJumpSetting = 0.15f;
        [SerializeField] private float inputBufferJumpCounter;

        [SerializeField] private float coyoteTimeSetting = 0.1f;
        [SerializeField] private float coyoteTimeCounter = 0.15f;

        [Header("Inner Workings")]

        [SerializeField] private float moveHorizontal;

        //Jump
        [SerializeField] private bool _canJump;
        [SerializeField] private bool _grounded;
        //[SerializeField] private bool _jumping;
        [SerializeField] private float moveVertical;
        //[SerializeField] private float _jumpCounter;
        [SerializeField] private Collider2D _groundHit;
        private float _axisX => movement.axisX;
        private bool _axisJump => movement.axisJump;

        //Timers
        [SerializeField] private Timer _timerJump;
        [SerializeField] private Timer _timerFall;
        [SerializeField] private Timer _timerCoyoteTime;
        [SerializeField] private List<Timer> _timers;



        [Header("Refs")]
        [SerializeField] private Rigidbody2D rb;
        [SerializeField] private PlayerInput movement;
        [SerializeField] private Transform _visual;
        [SerializeField] private Animator _animator;
        [SerializeField] private Collider2D _groundCheck;

        private static readonly int AnimVelocityX = Animator.StringToHash("VelocityX");
        private static readonly int AnimJump = Animator.StringToHash("Jump");

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            movement = GetComponent<PlayerInput>();
            _animator = _visual.GetComponent<Animator>();

            InitializeTimers();
        }

        private void InitializeTimers()
        {
            _timerJump = new Timer(_jumpTimeTotal, "_timerJump");
            _timerFall = new Timer(999f, "_timerFall");
            _timerCoyoteTime = new Timer(coyoteTimeSetting, "_timerCoyoteTimeSetting");

            _timers = new List<Timer>(3) {_timerJump, _timerFall, _timerCoyoteTime};
        }

        void Update()
        {

            InputBufferJump(_axisJump);
            OnJump(inputBufferJumpCounter > 0);

            _canJump = CanJump();

            // Timers
            UpdatingTimers();


            //Animations
            Animate();
            Flip(_axisX);
        }

        private void UpdatingTimers()
        {
            foreach (var timer in _timers)
            {
                if (timer.IsRunning)
                {
                    timer.Tick(Time.deltaTime);
                }
            }
        }

        private void FixedUpdate()
        {
            // Walk & Run
            moveHorizontal = FixedMove(_axisX);

            // Jump
            if (_timerJump.IsRunning)
            {
                moveVertical = FixedJump();
            }
            

            //Final using forces
            rb.linearVelocity = new Vector2(moveHorizontal, moveVertical);
        }


        //Visual Settings
        private void Animate()
        {
            _animator.SetFloat(AnimVelocityX, Mathf.Abs(_axisX));
            _animator.SetBool(AnimJump, !_grounded);
        }

        private void Flip(float _axisX)
        {
            if (_axisX >= 0)
            {
                transform.localEulerAngles = Vector3.zero;
            }
            else
            {
                transform.localEulerAngles = new Vector3(0, -180, 0);
            }
        }

        private void InputBufferJump(bool axisJump)
        {
            if (axisJump)
            {
                inputBufferJumpCounter = inputBufferJumpSetting;
            }
            else if(inputBufferJumpCounter > 0)
            {
                inputBufferJumpCounter -= Time.deltaTime;
            }
        }

        private bool CanJump()
        {
            _grounded = Grounded();
            if (_grounded)
            {
                coyoteTimeCounter = coyoteTimeSetting;
            }
            else if (coyoteTimeCounter > 0)
            {
                coyoteTimeCounter -= Time.deltaTime;
            }

            return coyoteTimeCounter > 0;
        }

       

        private float FixedMove(float axisX)
        {
            return axisX * _walkSpeed;
        }

        private float FixedJump()
        {
            if (_canJump)
            {
                var progress = inputBufferJumpCounter / _jumpTimeTotal;
                return _jumpForce;
            }
            return 0f;
        }

        //Events
        private void OnJump(bool inputJump)
        {
            if (inputJump && _canJump)
            {
                _timerJump.Start(_jumpTimeTotal);
            }
        }

        //Checks
        private bool Grounded()
        {
            //RaycastHit2D raycastHit = Physics2D.Raycast(_groundCheck.position, Vector2.down, 0.05f, _layerMaskJump);
            RaycastHit2D raycastHit = Physics2D.BoxCast(_groundCheck.bounds.center, _groundCheck.bounds.size, 0f, Vector2.down, 0.01f, _layerMaskJump);
            _groundHit = raycastHit.collider;




            return raycastHit.collider != null;
        }
    }
}

