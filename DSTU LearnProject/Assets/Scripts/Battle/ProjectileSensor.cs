using UnityEngine;
using UnityEngine.Events;

namespace DSTULearn
{
    public class ProjectileSensor : DebugMonoBehaivor
    {
        [SerializeField] private Collider2D _collider;
        [SerializeField] private UnityEvent _activated;
        void Start()
        {

        }
        private void OnTriggerEnter2D(Collider2D collision)
        {
            var damageble = collision.GetComponent<IDamageble>();
            if (damageble != null)
            {
                Debug.Log("OnTrigger");

                _activated.Invoke();
            }
        }
    }
}
