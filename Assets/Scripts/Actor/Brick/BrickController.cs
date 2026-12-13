using UnityEngine;

namespace Actor.Brick
{
    public class BrickController : MonoBehaviour
    {
        [SerializeField] private Mesh[] colorMeshes;
        [SerializeField] private int currentLife;

        private MeshRenderer meshRenderer;
        private MeshFilter meshFilter;
        private BoxCollider boxCollider;

        private void Awake()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            meshFilter = GetComponent<MeshFilter>();
            boxCollider = GetComponent<BoxCollider>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            int layer = collision.gameObject.layer;

            if (layer == Utils.GameLayers.Ball)
            {
                TakeDamage(1);
            }
        }

        public void Initialize(int life = 0)
        {
            currentLife = life;
    
            if (currentLife > 0)
            {
                meshRenderer.enabled = true;
                boxCollider.enabled = true;

                UpdateMesh();
            }
            else
            {
                meshRenderer.enabled = false;
                boxCollider.enabled = false;
            }
        }

        private void TakeDamage(int damage)
        {
            currentLife -= damage;
            UpdateMesh();

            if (currentLife <= 0)
            {
                Break();
            }
        }

        private void Break()
        {
            meshRenderer.enabled = false;
            boxCollider.enabled = false;

            DataManager.Instance.AddBreakScore();
        }

        private void UpdateMesh()
        {
            int index = currentLife - 1;

            if (index >= 0 && index < colorMeshes.Length)
            {
                meshFilter.sharedMesh = colorMeshes[index];
            }
        }
    }
}