using UnityEngine;

namespace DSTULearn
{
    public class AnimEventCutcher : DebugMonoBehaivor
    {
        [SerializeField] private PlayerAttack _playerAttack;
        void Start()
        {
        
        }

        public void AnimEvent()
        {
            _playerAttack.Attack();
        }

        public void AnimFinished()
        {

        }
    }
}
