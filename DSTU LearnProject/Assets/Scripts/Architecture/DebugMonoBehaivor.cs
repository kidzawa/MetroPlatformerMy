using UnityEngine;

namespace DSTULearn
{
    public class DebugMonoBehaivor : MonoBehaviour
    {
        [SerializeField] protected bool Debugging;

        protected void ConditDebugLog(string debugMessage)
        {
            if(Debugging)
                Debug.Log(debugMessage);
        }

    }
}
