using UnityEngine;

namespace DSTULearn
{
    public class DebugScriptableObject : ScriptableObject
    {
        [SerializeField] protected bool Debugging;

        protected void ConditDebugLog(string debugMessage)
        {
            if (Debugging)
                Debug.Log(debugMessage);
        }
    }
}
