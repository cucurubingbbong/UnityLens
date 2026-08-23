using UnityEngine;

namespace UnityLensDemo
{
    public sealed class UnityLensDemoComponent : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 6.5f;
        [SerializeField] private int health = 83;
        [SerializeField] private bool isGrounded = true;
        [SerializeField] private GameObject importantReference;
        [SerializeField] private GameObject brokenReference;

        public float MoveSpeed => moveSpeed;

        public int Health => health;

        public bool IsGrounded => isGrounded;

        public void Configure(GameObject reference)
        {
            importantReference = reference;
        }
    }
}
