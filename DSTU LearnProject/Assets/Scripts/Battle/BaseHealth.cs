using UnityEngine;
using UnityEngine.Events;

namespace DSTULearn
{
    public class BaseHealth : DebugMonoBehaivor, IDamageble
    {
        [SerializeField] private HealthBank _currentHealth;
        [SerializeField] private HealthStats _healthStats;

        public UnityEvent OnDie;

        public float HealthNorm => _currentHealth.HitPoints / _healthStats.MaxHealth.HitPoints;

        void Start()
        {
            _currentHealth.HitPoints = _healthStats.MaxHealth.HitPoints;
        }


        void Update()
        {
        
        }

        public void ReceiveDamage(float damage)
        {
            if (Debugging)
            {
                Debug.Log($"BaseHealth ReceiveDamage damage {damage}", this);
            }

            _currentHealth.HitPoints -= damage;

            if(_currentHealth.HitPoints <= 0)
            {
                if (Debugging)
                {
                    Debug.Log("BaseHealth ReceiveDamage dying", this);
                }

                OnDie.Invoke();

                Destroy(gameObject);
            }
        }
    }
}
