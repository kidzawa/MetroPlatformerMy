using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

namespace DSTULearn
{
    public class PlayerAttack : DebugMonoBehaivor
    {
        [SerializeField] private float _distance = 0.5f;


        [SerializeField] private ContactFilter2D _contactFilter = new ContactFilter2D();

        [Header("Refs")]
        [SerializeField] private Collider2D _collider;
        [SerializeField] private PlayerInput _playerInput;
        [SerializeField] private Animator _animator;
        [SerializeField] private AttackLogicMeele _attackLogicMeele;

        //Input
        private bool _inputAttack => _playerInput.InputAttack;



        private void Awake()
        {
            if (_playerInput == null)
            {
                _playerInput = GetComponentInParent<PlayerInput>();
            }
        }

        private void Update()
        {
            if (_inputAttack)
            {
                _animator.SetTrigger(_attackLogicMeele.AnimAttackParamHash);

                Vector2 castDir = transform.TransformDirection(Vector2.right);
                List<RaycastHit2D> raycastHits = new List<RaycastHit2D>();

                _collider.Cast(castDir, _contactFilter, raycastHits, _distance);

                foreach (var hit in raycastHits)
                {
                }
            }

        }

        public void Attack()
        {
            _attackLogicMeele.Attack(_collider, _contactFilter, _distance);
        }
    }
}
