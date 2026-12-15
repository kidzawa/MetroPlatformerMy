using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static Unity.U2D.Physics.PhysicsShape;
using static UnityEngine.RuleTile.TilingRuleOutput;

namespace DSTULearn
{
    [CreateAssetMenu(fileName = "AttackLogicMeele", menuName = "Scriptable Objects/AttackLogicMeele")]
    public class AttackLogicMeele : DebugScriptableObject
    {
        [SerializeField] public float Damage = 5f;

        [HideInInspector] public int AnimAttackParamHash;
        [SerializeField] protected string AnimAttackName;

        private void OnValidate()
        {
            AnimAttackParamHash = Animator.StringToHash(AnimAttackName);
        }

        public void Attack(Collider2D collider, ContactFilter2D contactFilter, float distance)
        {

            Vector2 castDir = collider.transform.TransformDirection(Vector2.right);
            List<RaycastHit2D> raycastHits = new List<RaycastHit2D>();

            collider.Cast(castDir, contactFilter, raycastHits, distance);

            foreach (var hit in raycastHits)
            {
                ConditDebugLog($"PlayerAttack.Attack hit: {hit.transform}");
                if (hit.transform.TryGetComponent<IDamageble>(out IDamageble dmgTarget))
                {
                    dmgTarget.ReceiveDamage(Damage);
                }
            }
        }
    }
}
