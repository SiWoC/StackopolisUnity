using UnityEngine;

namespace SiWoC.Stackopolis.BuildTower
{
    /// <summary>
    /// Physics feel for a block role (mass, gravity, bounce, damping).
    /// Shared by challenges and, later, Infinite difficulty materials.
    /// </summary>
    [CreateAssetMenu(fileName = "NewBlockProfile", menuName = "Stackopolis/Block Profile")]
    public class BlockProfile : ScriptableObject
    {
        [Tooltip("When set, BlockFactory instantiates this instead of the scene floor prefab.")]
        public GameObject prefabOverride;

        [Header("Rigidbody2D")]
        public float mass = 0.5f;
        public float gravityScale = 1f;
        public float linearDamping = 0f;
        public float angularDamping = 0.05f;

        [Header("Collider")]
        [Tooltip("Friction and bounciness. Leave empty to keep the prefab material.")]
        public PhysicsMaterial2D physicsMaterial;

        [Header("Crane")]
        [Tooltip("When true, hang from the spreader bar. When false, hang from the single hook.")]
        public bool useSpreaders = true;

        /// <summary>
        /// Applies mass, gravity, damping, and optional physics material to a spawned block.
        /// </summary>
        public void Apply(Rigidbody2D body, Collider2D collider)
        {
            if (body)
            {
                body.mass = mass;
                body.gravityScale = gravityScale;
                body.linearDamping = linearDamping;
                body.angularDamping = angularDamping;
            }

            if (collider && physicsMaterial)
                collider.sharedMaterial = physicsMaterial;
        }
    }
}
