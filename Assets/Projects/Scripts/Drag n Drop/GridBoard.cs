using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class GridBoard : MonoBehaviour
{
    #region Parameters

    [Header("Config")]
    [SerializeField] private Vector2Int size = new(8, 8);
    [SerializeField] private Vector2 cellSize = Vector2.one;
    [SerializeField] private LayerMask blockMask;

    private BoxCollider _box;
    private BoxCollider Box => _box ? _box : (_box = GetComponent<BoxCollider>());

    public Vector2Int Size => size;
    public Vector2 CellSize => cellSize;

    #endregion

    #region Cells

    public bool TryGetNearestFreeCell(Vector3 worldPosition, Collider self, Vector2Int footprint, out Vector3 nearestPosition)
    {
        nearestPosition = default;
        var shortestDistance = float.PositiveInfinity;
        var found = false;

        for (var x = 0; x <= size.x - footprint.x; x++)
        {
            for (var z = 0; z <= size.y - footprint.y; z++)
            {
                var position = GetCenter(new Vector2Int(x, z), footprint);
                var distance = (position - worldPosition).sqrMagnitude;

                if (distance >= shortestDistance || !IsCellFree(position, self))
                    continue;

                shortestDistance = distance;
                nearestPosition = new Vector3(position.x, 0, position.z);
                found = true;
            }
        }

        return found;
    }

    public Vector3 GetCenter(Vector2Int origin, Vector2Int footprint)
    {
        var local = new Vector3(
            Box.center.x + (origin.x + footprint.x * .5f - size.x * .5f) * cellSize.x,
            0,
            Box.center.y + (origin.y + footprint.y * .5f - size.y * .5f) * cellSize.y);

        return transform.TransformPoint(local);
    }

    public bool IsCellFree(Vector3 center, Collider self)
    {
        var halfExtents = self.bounds.extents * .95f;
        var hits = Physics.OverlapBox(
            center, halfExtents, self.transform.rotation, blockMask, QueryTriggerInteraction.Ignore);

        foreach (var hit in hits)
            if (hit != self)
                return false;

        return true;
    }

    public Vector2 ToCellSpace(Vector3 world)
    {
        var local = transform.InverseTransformPoint(world) - Box.center;
        return new Vector2(local.x / cellSize.x + size.x * .5f, local.z / cellSize.y + size.y * .5f);
    }

    #endregion

    private void OnDrawGizmos()
    {
        var y = transform.TransformPoint(Box.center + Vector3.up * Box.size.y * .5f).y;
        for (var x = 0; x < size.x; x++)
            for (var z = 0; z < size.y; z++)
            {
                Gizmos.matrix = Matrix4x4.TRS(GetCenter(new Vector2Int(x, z), Vector2Int.one), transform.rotation, Vector3.one);
                Gizmos.DrawWireCube(Vector3.zero, new Vector3(cellSize.x, .01f, cellSize.y));
            }
    }
}