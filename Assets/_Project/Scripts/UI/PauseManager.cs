using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseManager : MonoBehaviour
{
    public static bool IsPaused { get; private set; }

    [Header("UI 연결")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject settingsPanel;
    [SerializeField] private GameObject firstSelectedButton;

    // 실제 타이틀 scene 이름
    [Header("Scene 설정")]
    [SerializeField] private string titleSceneName = "TitleScene";

    private PlayerInputActions inputActions;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
        IsPaused = false;
        Time.timeScale = 1f;
    }

    private void OnEnable()
    {
        inputActions.UI.Enable();
        inputActions.UI.Pause.performed += OnPausePressed;
        inputActions.UI.Cancel.performed += OnCancelPressed;
    }

    private void OnDisable()
    {
        inputActions.UI.Pause.performed -= OnPausePressed;
        inputActions.UI.Cancel.performed -= OnCancelPressed;
        inputActions.UI.Disable();
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }

    private void OnPausePressed(InputAction.CallbackContext context)
    {
        if (MapManager.IsMapLocked)
        {
            MapManager.Instance?.CloseMap();
            return;
        }

        if (IsPaused) Resume();
        else Pause();
    }

    private void OnCancelPressed(InputAction.CallbackContext context)
    {
        if (MapManager.IsMapLocked)
        {
            MapManager.Instance?.CloseMap();
            return;
        }

        if (!IsPaused) return;
        Resume();
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null) pausePanel.SetActive(true);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        if (EventSystem.current != null && firstSelectedButton != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(firstSelectedButton);
        }
    }

    public void Resume()
    {
        IsPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null) pausePanel.SetActive(false);
        if (settingsPanel != null) settingsPanel.SetActive(false);

        if (EventSystem.current != null)
        {
            EventSystem.current.SetSelectedGameObject(null);
        }
    }

    public void OpenSettings()
    {
        if (settingsPanel == null) return;

        if (pausePanel != null) pausePanel.SetActive(false);
        settingsPanel.SetActive(true);
    }

    public void GoToTitle()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(titleSceneName);
    }
}