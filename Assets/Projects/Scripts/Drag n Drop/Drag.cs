using DG.Tweening;
using UnityEngine;

[RequireComponent(typeof(Collider), typeof(Rigidbody))]
public class Drag : MonoBehaviour
{
    #region Parameters
    private const float Skin = 0.005f;

    [Header("References")]
    [SerializeField] private Camera _cam;
    [SerializeField] private Collider dragSurface;
    [SerializeField] private GridBoard gridBoard;

    [Header("Config")]
    [SerializeField] private DragConfigSO _dragConfig;

    [Header("Visual")]
    [SerializeField] private Transform visual;

    private Rigidbody _rb;
    private Collider _blockCollider;
    private AudioSource _audioSource;

    private bool _isDragging;
    private Vector3 _grabOffset;
    private Vector3 _target;
    private Vector3 _dragStartPosition;
    private Vector3 _velocity;

    private BlockColor _color;
    private InputHandler inputHandler;

    public bool Dragging => _isDragging;
    public Vector2Int Footprint => _dragConfig.footprint;
    public bool Touched { get; private set; }

    #endregion

    #region Unity lifecycle

    private void Awake()
    {
        _blockCollider = GetComponent<Collider>();
        _rb = GetComponent<Rigidbody>();
        _rb.isKinematic = true;
        _color = GetComponent<BlockColor>();
        _rb.interpolation = RigidbodyInterpolation.Interpolate;
        if (_dragConfig == null)
        {
            Debug.LogError("[Drag] Cube Config is null");
            return;
        }

        if (visual == null) visual = transform.GetChild(0).transform;

        var box = (BoxCollider)_blockCollider;
        box.center = Vector3.zero;
        box.size = new Vector3(box.size.x - _dragConfig.Gap, box.size.y, box.size.z - _dragConfig.Gap);
    }

    private void Start()
    {
        if (_cam == null)
            _cam = Camera.main;

        if (_audioSource == null) _audioSource = _cam.gameObject.GetComponent<AudioSource>();

        inputHandler = InputHandler.Instance;

        if (inputHandler == null) return;
        inputHandler.OnInputStarted += HandleInputStarted;
        inputHandler.OnInputReleased += HandleInputReleased;

        if (gridBoard.TryGetNearestFreeCell(transform.position, _blockCollider, _dragConfig.footprint, out Vector3 snap))
            transform.position = snap;
    }

    private void OnDisable()
    {
        if (visual != null) visual.DOKill();

        if (inputHandler == null) return;

        inputHandler.OnInputStarted -= HandleInputStarted;
        inputHandler.OnInputReleased -= HandleInputReleased;
    }

    private void Update()
    {
        if (!_isDragging) return;
#if UNITY_EDITOR
        var ray = _cam.ScreenPointToRay(inputHandler.MousePos());
#else
        var ray = _cam.ScreenPointToRay(inputHandler.TouchPos());
#endif

        if (dragSurface.Raycast(ray, out var hit, Mathf.Infinity))
        {
            _target = hit.point + _grabOffset;
            // Debug.Log($"[Drag] Target: {_target}");
        }

        // tilting
        var t = Vector3.ClampMagnitude(_velocity / 10f, 1f) * _dragConfig.maxTilt;
        var want = Quaternion.Euler(t.z, 0f, -t.x);
        visual.localRotation = Quaternion.Slerp(visual.localRotation, want, 1f - Mathf.Exp(-20f * Time.deltaTime));
    }

    private void FixedUpdate()
    {
        if (!_isDragging) return;

        var before = _rb.position;
        var delta = (_target - transform.position) * (1f - Mathf.Exp(-_dragConfig.follow * Time.fixedDeltaTime));
        Move(new Vector3(delta.x, 0f, 0f));
        Move(new Vector3(0f, 0f, delta.z));
        _velocity = (_rb.position - before) / Time.fixedDeltaTime;

        // Debug.Log($"[Drag] Delta: {delta}");
    }


    #endregion

    #region Events

    private void HandleInputStarted()
    {
        TryBeginDrag();
    }

    private void HandleInputReleased()
    {
        if (!_isDragging) return;
        _isDragging = false;

        var from = transform.position;

        if (gridBoard.TryGetNearestFreeCell(transform.position, _blockCollider, _dragConfig.footprint, out var snap))
        {
            transform.position = snap;
        }
        else
        {
            transform.position = _dragStartPosition;
        }
        Physics.SyncTransforms();

        AudioClip dropAudio = _dragConfig.dropClip[Random.Range(0, _dragConfig.dropClip.Length)];
        _audioSource.PlayOneShot(dropAudio, Random.Range(_dragConfig.minPitch, _dragConfig.maxPitch));

        var offset = transform.InverseTransformVector(from - transform.position);
        offset.y = visual.localPosition.y;
        visual.DOKill();
        visual.localPosition = offset;
        visual.DOLocalMove(Vector3.zero, 0.4f).SetEase(Ease.OutBounce);
        visual.DOScale(1f, 0.2f);
        visual.DOLocalRotateQuaternion(Quaternion.identity, 0.2f);
    }

    #endregion

    #region Drag

    private void TryBeginDrag()
    {
#if UNITY_EDITOR
        var ray = _cam.ScreenPointToRay(inputHandler.MousePos());
#else
        var ray = _cam.ScreenPointToRay(inputHandler.TouchPos());
#endif
        if (!Physics.Raycast(ray, out var hit, Mathf.Infinity, ~0, QueryTriggerInteraction.Ignore) || hit.collider != _blockCollider) return;
        if (!dragSurface.Raycast(ray, out var surfaceHit, Mathf.Infinity)) return;

        _dragStartPosition = transform.position;
        // transform.position = new Vector3(transform.position.x, _dragConfig.dragHeight, transform.position.z);
        _grabOffset = transform.position - surfaceHit.point;
        _target = transform.position;
        _isDragging = true;
        Touched = true;

        AudioClip pickAudio = _dragConfig.pickClip[Random.Range(0, _dragConfig.pickClip.Length)];
        _audioSource.PlayOneShot(pickAudio, Random.Range(_dragConfig.minPitch, _dragConfig.maxPitch));

        visual.DOKill();
        visual.DOScale(_dragConfig.dragScale, 0.1f).SetEase(Ease.OutQuad);
        visual.DOLocalMoveY(_dragConfig.dragHeight, 0.1f).SetEase(Ease.OutQuad);
    }

    private void Move(Vector3 delta)
    {
        var dist = delta.magnitude;
        if (dist < 0.0001f) return;

        // Debug.Log($"[Drag] Distance: {dist}");

        var dir = delta / dist;
        var nearest = dist + Skin;

        foreach (var h in _rb.SweepTestAll(dir, dist + Skin, QueryTriggerInteraction.Ignore))
        {
            var exit = h.collider.GetComponentInParent<ExitColor>();
            if (exit != null && exit.CanPass(_blockCollider, _color.ColorBlock, _dragConfig.footprint))
                continue;

            nearest = Mathf.Min(nearest, h.distance);
        }

        dist = Mathf.Max(0f, Mathf.Min(dist, nearest - Skin));
        _rb.position += dir * dist;
    }

    #endregion
}