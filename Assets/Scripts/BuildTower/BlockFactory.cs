using System.Collections.Generic;
using SiWoC.Stackopolis.Globals;
using UnityEngine;

namespace SiWoC.Stackopolis.BuildTower
{
    public class BlockFactory : MonoBehaviour
    {
        [SerializeField] GameObject floorPrefab;

        BuildSession buildSession;
        readonly List<Vector2> shapePoints = new List<Vector2>();
        int nextSortingOrder;

        void Awake()
        {
            buildSession = BuildSession.Instance;
        }

        public Block CreateBottom()
        {
            // The bottom starts a run, so sorting orders count up from 0 again.
            nextSortingOrder = 0;
            BuildingTheme theme = buildSession.CurrentTheme;
            Sprite sprite = UseTowerTypeSprite()
                ? theme.GetBottom(buildSession.TowerTypeToBuild)
                : theme.GetRandomBottom();
            return Create(sprite, BlockType.Bottom);
        }

        public Block CreateMiddle()
        {
            BuildingTheme theme = buildSession.CurrentTheme;
            bool alternate = false;
            Sprite sprite = UseTowerTypeSprite()
                ? theme.GetMiddle(buildSession.TowerTypeToBuild, out alternate)
                : theme.GetRandomMiddle();
            Block block = Create(sprite, BlockType.Middle);
            block.alternate = alternate;
            return block;
        }

        public Block CreateRoof()
        {
            BuildingTheme theme = buildSession.CurrentTheme;
            Sprite sprite = UseTowerTypeSprite()
                ? theme.GetRoof(buildSession.TowerTypeToBuild)
                : theme.GetRandomRoof();
            return Create(sprite, BlockType.Roof);
        }

        bool UseTowerTypeSprite()
        {
            GameMode mode = buildSession.GameMode;
            return mode == GameMode.Infinite || mode == GameMode.Classic;
        }

        Block Create(Sprite sprite, BlockType type)
        {
            BlockProfile profile = buildSession.ProfileFor(type);
            GameObject prefab = profile && profile.prefabOverride ? profile.prefabOverride : floorPrefab;

            GameObject blockObject = Instantiate(prefab);
            blockObject.name = sprite.name;
            blockObject.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);

            SpriteRenderer spriteRenderer = blockObject.GetComponent<SpriteRenderer>();
            spriteRenderer.sprite = sprite;
            // Each new block draws in front of the blocks created before it.
            spriteRenderer.sortingOrder = nextSortingOrder++;

            Bounds shape = ColliderBounds(sprite);
            BoxCollider2D box = blockObject.GetComponent<BoxCollider2D>();
            if (box)
            {
                box.size = shape.size;
                box.offset = shape.center;
            }

            // The block hangs from the top of its collider, above the collider's centre.
            Transform blockHang = blockObject.transform.Find("Hang");
            if (blockHang)
                blockHang.localPosition = new Vector3(shape.center.x, shape.max.y, 0f);

            Rigidbody2D body = blockObject.GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Kinematic;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;

            Collider2D collider = box ? box : blockObject.GetComponent<Collider2D>();
            if (profile)
                profile.Apply(body, collider);

            Block block = blockObject.GetComponent<Block>();
            block.type = type;
            return block;
        }

        /// <summary>
        /// Collider rectangle for the sprite, in the block's local units: the bounding box of the
        /// sprite's physics shape (Sprite Editor, Custom Physics Shape). A sprite with no physics
        /// shape uses its sprite bounds.
        /// </summary>
        Bounds ColliderBounds(Sprite sprite)
        {
            int shapeCount = sprite.GetPhysicsShapeCount();
            if (shapeCount == 0)
                return sprite.bounds;

            Vector2 min = new Vector2(float.PositiveInfinity, float.PositiveInfinity);
            Vector2 max = new Vector2(float.NegativeInfinity, float.NegativeInfinity);
            for (int i = 0; i < shapeCount; i++)
            {
                sprite.GetPhysicsShape(i, shapePoints);
                for (int p = 0; p < shapePoints.Count; p++)
                {
                    min = Vector2.Min(min, shapePoints[p]);
                    max = Vector2.Max(max, shapePoints[p]);
                }
            }

            Bounds bounds = new Bounds();
            bounds.SetMinMax(min, max);
            return bounds;
        }
    }
}
