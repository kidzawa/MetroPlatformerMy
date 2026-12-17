using UnityEngine;
using UnityEngine.UI;

namespace DSTULearn
{
    public class UIPlayerHealth : MonoBehaviour
    {
        [SerializeField] private Slider _playerHealth;
        [SerializeField] private BaseHealth _health;

        void Start()
        {
        
        }

        void Update()
        {
            _playerHealth.value = _health.HealthNorm;
        }
    }
}
