using TMPro;
using UnityEngine;

namespace Actor
{
    public class Brick : MonoBehaviour
    {
        [SerializeField] private Mesh[] colorMeshes;
        [SerializeField] private int currentLife;
        [SerializeField] private TextMeshPro lifeText;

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
                Actor.Ball ball = collision.gameObject.GetComponent<Actor.Ball>();
                int damage = ball.Damage;
                TakeDamage(damage);
            }
        }

        public void Initialize(int life = 0)
        {
            currentLife = life;
            UpdateLifeText();
    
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
            UpdateLifeText();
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

        private void UpdateLifeText()
        {
            if(currentLife <= 0)
            {
                lifeText.text = "";
            }
            else
            {
                lifeText.text = currentLife.ToString();
            }
        }
    }
}