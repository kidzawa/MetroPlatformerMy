using UnityEngine;

namespace DSTULearn
{
    public class Box : MonoBehaviour, IDamageble
    {
        void Start()
        {
        
        }

        public void ReceiveDamage(float damage)
        {
            Destroy(gameObject);
        }
    }
}
