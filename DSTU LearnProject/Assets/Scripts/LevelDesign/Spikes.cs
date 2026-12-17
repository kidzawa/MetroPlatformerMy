using Unity.Cinemachine;
using UnityEngine;

namespace DSTULearn
{
    public class Spikes : DebugMonoBehaivor
    {
        [SerializeField] private float _damage = 10f;
        void Start()
        {
        
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            var damageble = collision.GetComponent<IDamageble>();
            if (damageble != null) {
                Debug.Log("OnTrigger");

                damageble.ReceiveDamage(_damage);
            }
        }
    }
}
