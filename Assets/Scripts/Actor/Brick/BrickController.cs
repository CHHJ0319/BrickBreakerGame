using System;
using UnityEngine;

namespace Actor.Brick
{
    public class BrickController : MonoBehaviour
    {
        [SerializeField] private Mesh[] colorMeshes;
        [SerializeField] private int life;

        private MeshRenderer meshRenderer;
        private MeshFilter meshFilter;
        private BoxCollider boxCollider;

        private void Awake()
        {
            meshRenderer = GetComponent<MeshRenderer>();
            meshFilter = GetComponent<MeshFilter>();
            boxCollider = GetComponent<BoxCollider>();

            Initialize();
        }

        private void OnCollisionEnter(Collision collision)
        {
            int layer = collision.gameObject.layer;

            if (layer == Utils.GameLayers.Ball)
            {
                TakeDamage(1);
            }
        }

        public void Initialize()
        {
            life = 1;

            UpdateMesh();

            meshRenderer.enabled = true;
            boxCollider.enabled = true;
        }

        private void TakeDamage(int damage)
        {
            life -= damage;
            UpdateMesh();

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

        private void UpdateMesh()
        {
            int index = life - 1;

            if (index >= 0 && index < colorMeshes.Length)
            {
                meshFilter.sharedMesh = colorMeshes[index];
            }
        }
    }
}