using System.Collections;
using UnityEngine;

namespace DSTULearn
{
    public class SelfDestruction : MonoBehaviour
    {
        [SerializeField] private float _lifeTime = 0.25f;

        void Start()
        {
            StartCoroutine(DestroyItSelf(_lifeTime));
        }

        private IEnumerator DestroyItSelf(float lifeTime)
        {
            yield return new WaitForSeconds(lifeTime);
            Destroy(gameObject);
        }
    }
}
