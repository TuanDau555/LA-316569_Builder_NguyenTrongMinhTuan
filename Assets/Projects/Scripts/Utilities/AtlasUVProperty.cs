
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(MeshFilter), typeof(Renderer))]
public class AtlasUVProperty : MonoBehaviour
{
    static readonly int UVRectID = Shader.PropertyToID("_UVRect");

    [ContextMenu("Refresh UV Rect")]
    public void RefreshUVRect()
    {
        Mesh mesh = GetComponent<MeshFilter>().sharedMesh;
        Renderer targetRenderer = GetComponent<Renderer>();

        if (mesh == null || targetRenderer == null)
            return;

        Vector2[] uvs = mesh.uv;

        if (uvs == null || uvs.Length == 0)
            return;

        Vector2 min = new(float.MaxValue, float.MaxValue);
        Vector2 max = new(float.MinValue, float.MinValue);

        foreach (Vector2 uv in uvs)
        {
            min = Vector2.Min(min, uv);
            max = Vector2.Max(max, uv);
        }

        Vector2 size = max - min;

        Vector4 uvRect = new Vector4(
            min.x,
            min.y,
            size.x,
            size.y
        );

        MaterialPropertyBlock block = new();
        targetRenderer.GetPropertyBlock(block);
        block.SetVector(UVRectID, uvRect);
        targetRenderer.SetPropertyBlock(block);
    }

    void OnEnable()
    {
        RefreshUVRect();
    }

    void OnValidate()
    {
        RefreshUVRect();
    }
}
