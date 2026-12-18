using UnityEngine;

[CreateAssetMenu(fileName = "DragConfig_", menuName = "Game/Drag")]
public class DragConfigSO : ScriptableObject
{
    [Header("Cube Config")]
    public float Gap = 0.2f;
    public Vector2Int footprint = Vector2Int.one;
    public float dragHeight;
    public float follow = 25f;
    public float maxTilt = 7f;
    public float dragScale = 1.15f;
    public LayerMask blockMask;

    [Header("SFX")]
    [Range(1, 10)]

    public float maxPitch;

    [Range(1, 10)]
    public float minPitch;

    public AudioClip[] pickClip;
    public AudioClip[] dropClip;
}