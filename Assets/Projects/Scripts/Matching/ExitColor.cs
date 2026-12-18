using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class ExitColor : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private MatchColor _matchColor;
    [SerializeField] private Vector2Int _footprint = Vector2Int.one;
    [SerializeField] private float matchBlockScale = 1.15f;

    [Header("SFX")]
    [SerializeField] private AudioClip[] destroyAudio;
    private AudioSource audioSource;

    private Collider _collider;

    #region Unity lifecycle

    private void Awake()
    {
        _collider = GetComponent<Collider>();
        audioSource = Camera.main.gameObject.GetComponent<AudioSource>();
    }

    private void OnTriggerStay(Collider other)
    {
        BlockColor block = other.GetComponent<BlockColor>();
        Drag drag = other.GetComponent<Drag>();

        if (block == null || !Matched(block.ColorBlock, drag.Footprint)) return;
        if (drag == null || !drag.Touched) return;

        other.enabled = false; // prevent checking too much
        drag.enabled = false;

        Vector3 center = _collider.bounds.center;

        DOTween.Sequence()
            .Join(block.transform.DOMove(new Vector3(center.x, block.transform.position.y, center.z), 0.2f).SetEase(Ease.InQuad))
            .Join(block.transform.DOScale(0f, 0.2f).SetEase(Ease.InBack))
            .SetLink(block.gameObject)
            .OnComplete(() =>
            {
                Destroy(block.gameObject);
                var clip = destroyAudio[Random.Range(0, destroyAudio.Length)];
                audioSource.PlayOneShot(clip);
                gameObject.transform.parent.DOPunchScale(Vector3.one * matchBlockScale, 0.2f).SetEase(Ease.OutBounce);
                GameManager.Instance.BlockCleared();
            });
    }

    #endregion

    #region Matching

    public bool Matched(MatchColor color, Vector2Int footprint)
    {
        return color == _matchColor && (footprint.x == _footprint.x || footprint.y == _footprint.y || footprint.x == _footprint.y);
    }

    public bool CanPass(Collider block, MatchColor color, Vector2Int footprint) => Matched(color, footprint) && Fits(block);

    private bool Fits(Collider block)
    {
        // left or right check
        var axis = Mathf.Abs(transform.right.x) > .5f ? Vector3.right : Vector3.forward;

        var e = _collider.bounds;
        var b = block.bounds;

        var exitHalf = Vector3.Dot(e.extents, axis);
        var blockHalf = Vector3.Dot(b.extents, axis);
        var offset = Mathf.Abs(Vector3.Dot(b.center - e.center, axis));

        return offset + blockHalf <= exitHalf;
    }

    #endregion
}