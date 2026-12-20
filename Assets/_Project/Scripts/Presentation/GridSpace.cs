using UnityEngine;

// The one place that knows how grid coordinates map to the scene.
public class GridSpace : MonoBehaviour
{
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private float unitHeight = 0.5f;
    [SerializeField] private Transform gridOrigin;   // optional; falls back to this object's transform

    public float CellSize => cellSize;
    private Vector3 Origin => gridOrigin != null ? gridOrigin.position : transform.position;

    public Vector3 CellToFloor(GridPos p) =>
        Origin + new Vector3((p.x + 0.5f) * cellSize, 0f, (p.y + 0.5f) * cellSize);

    public Vector3 CellToWorld(GridPos p) => CellToFloor(p) + Vector3.up * unitHeight;

    public GridPos WorldToCell(Vector3 world)
    {
        Vector3 local = world - Origin;
        return new GridPos(Mathf.FloorToInt(local.x / cellSize), Mathf.FloorToInt(local.z / cellSize));
    }

    public bool TryGetCellUnderRay(Ray ray, out GridPos cell)
    {
        if (TryGetFloorPoint(ray, out Vector3 point))
        {
            cell = WorldToCell(point);
            return true;
        }
        cell = default;
        return false;
    }
    public bool TryGetFloorPoint(Ray ray, out Vector3 point)
    {
        var floor = new Plane(Vector3.up, Origin);
        if (floor.Raycast(ray, out float dist))
        {
            point = ray.GetPoint(dist);
            return true;
        }
        point = default;
        return false;
    }
}