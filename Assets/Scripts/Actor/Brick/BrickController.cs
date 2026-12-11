using UnityEngine;

namespace Actor.Brick
{
    public class BrickController : MonoBehaviour
    {
        [SerializeField] private int life;

        private MeshRenderer meshRenderer;
        private BoxCollider boxCollider;

        private void Awake()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            boxCollider = GetComponent<BoxCollider>();

            Initialize();
        }

        public void Initialize()
        {
            life = 1;

            meshRenderer.enabled = true;
            boxCollider.enabled = true;
        }

        private void TakeDamage(int damage)
        {
            life -= damage;

            if (life <= 0)
            {
                Break();
            }
        }

        private void Break()
        {
            meshRenderer.enabled = false;
            boxCollider.enabled = false;
        }
    }
}