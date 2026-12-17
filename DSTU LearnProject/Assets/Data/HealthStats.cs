using UnityEngine;

namespace DSTULearn
{
    [CreateAssetMenu(fileName = "HealthStats", menuName = "Scriptable Objects/HealthStats")]
    public class HealthStats : ScriptableObject
    {
        public HealthBank MaxHealth;
    }
}
