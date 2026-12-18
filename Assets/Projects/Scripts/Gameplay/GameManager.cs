using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameManager : Singleton<GameManager>
{
    #region Parameters

    [Header("Level")]
    [SerializeField] private LevelConfigSO levelConfig;
    [SerializeField] private int startLevel;
    [SerializeField] private bool test;

    [Header("Reference")]
    [SerializeField] private CountDownController countdown;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI levelText;
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TextMeshProUGUI conditionText;
    [SerializeField] private Button continueButton;

    [SerializeField] private string loseText;
    [SerializeField] private string winText;

    private int _remaining;
    private bool _ended;
    private int _levelIndex;
    private GameObject _levelPrefab;

    #endregion

    #region Unity lifecycle

    protected override void Awake()
    {
        base.Awake();
        if (endPanel != null) endPanel.SetActive(false);
    }

    private void Start()
    {
        if (test) return;
        LoadLevel(startLevel);
    }

    private void OnEnable()
    {
        if (countdown == null) return;
        countdown.OnTimeUp += Lose;
    }
    private void OnDisable()
    {
        if (countdown == null) return;
        countdown.OnTimeUp -= Lose;
    }

    #endregion

    #region Un/Register

    public void Register() => _remaining++;

    public void BlockCleared()
    {
        if (--_remaining > 0) return;

        End(endPanel, winText);

        bool validLevel = _levelIndex + 1 < levelConfig.levels.Length;
        continueButton.gameObject.SetActive(validLevel);

        Debug.Log("[GameManager] Win");
    }

    #endregion

    #region Levels

    private void LoadLevel(int index)
    {
        _levelIndex = index;
        var level = levelConfig.levels[index];

        if (_levelPrefab != null)
            Destroy(_levelPrefab);

        _remaining = 0;
        _ended = false;
        Time.timeScale = 1f;
        endPanel.SetActive(false);

        _levelPrefab = Instantiate(level.levelPrefab);
        if (levelText != null)
            levelText.text = level.levelName;
        countdown.Begin(level.countdownTime);
    }

    #endregion

    #region Game Condition

    private void Lose()
    {
        Debug.Log("[GameManager] Lose");
        End(endPanel, loseText);
        continueButton.gameObject.SetActive(false);
    }

    private void End(GameObject panel, string condition)
    {
        if (_ended) return;
        _ended = true;
        if (panel == null)
        {
            Debug.LogError("[GameManager] Some panels are null");
        }
        else
        {
            panel.SetActive(true);
            conditionText.text = condition;
        }

        Time.timeScale = 0f;
    }

    public void Restart()
    {
        LoadLevel(_levelIndex);
    }

    [ContextMenu("NextLevel")]
    public void NextLevel()
    {
        LoadLevel(_levelIndex + 1);
    }

    #endregion
}