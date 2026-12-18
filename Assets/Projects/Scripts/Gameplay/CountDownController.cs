using System;
using TMPro;
using UnityEngine;

public class CountDownController : MonoBehaviour
{
    #region Parameters

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI countdownText;

    private CountdownTimer _timer;
    private InputHandler inputHandler;

    private bool _hasLost;

    public event Action OnTimeUp;

    #endregion

    #region Unity lifecycle

    private void Start()
    {
        inputHandler = InputHandler.Instance;

        if (inputHandler == null) return;
        inputHandler.OnInputStarted += HandleInputStarted;
    }

    private void Update()
    {
        CountingDown();
    }

    private void OnDisable()
    {
        if (inputHandler == null) return;
        inputHandler.OnInputStarted -= HandleInputStarted;
    }

    #endregion

    #region Events

    private void HandleInputStarted()
    {
        _timer.Resume();
    }

    #endregion

    #region Countdown

    public void Begin(float duration)
    {
        _timer = new CountdownTimer(duration);
        _timer.Start();
        _hasLost = false;
        UpdateText();
        _timer.Stop();
    }

    private void CountingDown()
    {
        if (_timer == null || !_timer.IsRunning) return;

        _timer.Tick(Time.deltaTime);
        UpdateText();

        if (_timer.IsFinished && !_hasLost)
        {
            _hasLost = true;
            OnTimeUp?.Invoke();
            Debug.Log("[CountDownController] time is up");
        }
    }

    #endregion

    #region UI

    private void UpdateText()
    {
        int seconds = Mathf.CeilToInt(_timer.GetTime());
        int minutes = seconds / 60;
        int remainingSeconds = seconds % 60;

        countdownText.text = minutes + ":" + remainingSeconds.ToString("00");
    }

    #endregion
}