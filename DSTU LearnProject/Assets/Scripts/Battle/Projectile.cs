using System;
using UnityEngine;

namespace DSTULearn
{
    public class Projectile : DebugMonoBehaivor
    {
        [Header("Settings")]
        [SerializeField] private float _speed = 6f;
        [SerializeField] private float _damage = 6f;
        [SerializeField] private Vector3 _direction = Vector3.right;

        [Header("Refs")]
        [SerializeField] private Rigidbody2D _rigidbody;
        [SerializeField] private Collider2D _colliderProj;
        [SerializeField] private SelfDestruction _selfDestruction;



        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Awake()
        {
            if (_colliderProj == null)
            {
                _colliderProj = GetComponent<Collider2D>();
            }
        }

        // Update is called once per frame
        void FixedUpdate()
        {
            _rigidbody.linearVelocity = _direction.normalized * _speed;
        }

        internal void Initialize(float speed, Vector3 direction, Collider2D colliderSpawner = null)
        {
            _speed = speed;
            _direction = direction;

            if (direction.x > 0)
            {
                transform.localEulerAngles = Vector3.zero;
            }
            else if(direction.x < 0)
            {
                transform.localEulerAngles = new Vector3(0, -180, 0);
            }
            else if (direction.y > 0)
            {
                transform.localEulerAngles = new Vector3(0, -180, 0);
            }
            else if (direction.y < 0)
            {
                transform.localEulerAngles = new Vector3(-180, 0, 0);
            }

            if (colliderSpawner != null)
            {
                Physics2D.IgnoreCollision(colliderSpawner, _colliderProj);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            _selfDestruction.enabled = true;
            _speed = 0f;
            var damageble = collision.GetComponent<IDamageble>();
            if (damageble != null)
            {
                Debug.Log("OnTrigger");

                damageble.ReceiveDamage(_damage);
            }
        }
    }
}
