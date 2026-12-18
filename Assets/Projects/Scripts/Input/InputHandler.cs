using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandler : Singleton<InputHandler>
{
    #region Parameters

    [Header("Input Action Asset")]
    [SerializeField] private InputActionAsset _inputActions;

    private InputAction _pressAction;

    public event Action OnInputStarted;
    public event Action OnInputReleased;

    #endregion

    #region Unity lifecycle

    protected override void Awake()
    {
        base.Awake();
        if (_inputActions == null)
        {
            Debug.LogError("[PlayerInputHandler] No InputActions assinged");
            return;
        }

        _pressAction = _inputActions
                        .FindActionMap("Player", throwIfNotFound: true)
                        .FindAction("Click", throwIfNotFound: true);

    }

    private void OnEnable()
    {
        if (_pressAction == null) return;

        _pressAction.Enable();

        _pressAction.started += OnPressStarted;
        _pressAction.canceled += OnPressReleased;
    }

    private void OnDisable()
    {
        if (_pressAction == null) return;

        _pressAction.started -= OnPressStarted;
        _pressAction.canceled -= OnPressReleased;

        _pressAction.Disable();

    }

    #endregion

    #region Input API

    public Vector2 MousePos()
    {
        return Mouse.current.position.ReadValue();
    }

    public Vector2 TouchPos()
    {
        return Touchscreen.current.primaryTouch.position.ReadValue();
    }

    #endregion

    #region Input events

    private void OnPressStarted(InputAction.CallbackContext context)
    {
        OnInputStarted?.Invoke();
    }

    private void OnPressReleased(InputAction.CallbackContext context)
    {
        OnInputReleased?.Invoke();
    }

    #endregion
}