using System;
using UnityEngine;

namespace SiWoC.Stackopolis.BuildTower
{
    public enum BlockType
    {
        Bottom,
        Middle,
        Roof
    }

    public class Block : MonoBehaviour
    {
        public BlockType type;
        public bool perfect;
        /// <summary>
        /// True for a middle built from the theme's alternate sprite; the main variant is false.
        /// </summary>
        public bool alternate;

        public event Action<Block> FellBelowValidY;

        Block support;
        float destroyBelowY;
        float fallSlack;
        bool watchSupport;
        bool watchDestroy;
        bool breached;

        /// <summary>
        /// Floor this block landed on; null for the tower base.
        /// </summary>
        public Block Support => support;

        public void ArmInTower(Block support, float destroyBelowY, float fallSlack)
        {
            this.support = support;
            this.destroyBelowY = destroyBelowY;
            this.fallSlack = fallSlack;
            watchSupport = support != null;
            watchDestroy = true;
            breached = false;
        }

        public void ArmDebris(float destroyBelowY)
        {
            this.destroyBelowY = destroyBelowY;
            support = null;
            watchSupport = false;
            watchDestroy = true;
            breached = false;
            FellBelowValidY = null;
        }

        public void Disarm()
        {
            support = null;
            watchSupport = false;
            watchDestroy = false;
            FellBelowValidY = null;
        }

        /// <summary>
        /// True while this block is high enough above its support and its centre is over that support.
        /// </summary>
        public bool IsWithinValidY()
        {
            if (!support)
                return true;

            float bottom = GetComponent<Collider2D>().bounds.min.y;
            float top = support.GetComponent<Collider2D>().bounds.max.y;
            return bottom > top - fallSlack && IsOver(support);
        }

        /// <summary>
        /// True when this block's centre is within the floor's width, measured along that floor's own axis.
        /// </summary>
        public bool IsOver(Block floor)
        {
            BoxCollider2D below = floor.GetComponent<BoxCollider2D>();
            float halfWidth = below.size.x * Mathf.Abs(floor.transform.lossyScale.x) * 0.5f;
            return Mathf.Abs(LateralOffset(GetComponent<Collider2D>(), below)) < halfWidth;
        }

        /// <summary>
        /// Signed distance from the support's centre to the block's centre, measured along the support's own
        /// horizontal axis. Zero when the block sits flush on the support, at any lean.
        /// </summary>
        public static float LateralOffset(Collider2D block, Collider2D support)
        {
            Vector2 delta = block.bounds.center - support.bounds.center;
            return Vector2.Dot(delta, support.transform.right);
        }

        void FixedUpdate()
        {
            if (!watchSupport && !watchDestroy)
                return;

            if (watchSupport && !breached && !IsWithinValidY())
            {
                breached = true;
                FellBelowValidY?.Invoke(this);
            }

            if (watchDestroy && GetComponent<Collider2D>().bounds.min.y < destroyBelowY)
            {
                Disarm();
                Destroy(gameObject);
            }
        }
    }
}
