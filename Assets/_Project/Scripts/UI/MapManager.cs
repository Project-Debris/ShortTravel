using UnityEngine;
using UnityEngine.InputSystem;

public class MapManager : MonoBehaviour
{
    public enum MapMode { Closed, Peek, Locked }

    public static MapManager Instance { get; private set; }
    public static bool IsMapLocked { get; private set; }

    [Header("UI 연결")]
    [SerializeField] private CanvasGroup mapCanvasGroup;

    [Header("투명도 및 더블탭 설정")]
    [SerializeField] private float peekAlpha = 0.5f;
    [SerializeField] private float lockedAlpha = 1f;
    [SerializeField] private float holdDelay = 0.25f;
    [SerializeField] private float doubleTapTime = 0.25f;

    private PlayerInputActions inputActions;
    private MapMode currentMode = MapMode.Closed;
    private float lastTapTime = -1f;

    private bool isHolding;
    private float holdTimer;

    private void Awake()
    {
        Instance = this;
        inputActions = new PlayerInputActions();
        SetMode(MapMode.Closed);
    }

    private void OnEnable()
    {
        inputActions.UI.Enable();
        inputActions.UI.Map.started += OnMapStarted;
        inputActions.UI.Map.canceled += OnMapCanceled;
    }

    private void OnDisable()
    {
        inputActions.UI.Map.started -= OnMapStarted;
        inputActions.UI.Map.canceled -= OnMapCanceled;
        inputActions.UI.Disable();
    }

    private void OnDestroy()
    {
        inputActions?.Dispose();
    }

    private void Update()
    {
        if (PauseManager.IsPaused)
        {
            isHolding = false;
            holdTimer = 0f;
            return;
        }

        if (isHolding && currentMode == MapMode.Closed)
        {
            holdTimer += Time.unscaledDeltaTime;
            if (holdTimer >= holdDelay)
            {
                SetMode(MapMode.Peek);
            }
        }
    }

    private void OnMapStarted(InputAction.CallbackContext context)
    {
        if (PauseManager.IsPaused) return;

        if (currentMode == MapMode.Locked)
        {
            CloseMap();
            return;
        }

        if (Time.unscaledTime - lastTapTime <= doubleTapTime)
        {
            isHolding = false;
            holdTimer = 0f;
            SetMode(MapMode.Locked);
            lastTapTime = -1f;
        }
        else
        {
            isHolding = true;
            holdTimer = 0f;
            lastTapTime = Time.unscaledTime;
        }
    }

    private void OnMapCanceled(InputAction.CallbackContext context)
    {
        isHolding = false;
        holdTimer = 0f;

        if (currentMode == MapMode.Peek)
        {
            SetMode(MapMode.Closed);
        }
    }

    public void CloseMap()
    {
        isHolding = false;
        holdTimer = 0f;
        SetMode(MapMode.Closed);
        lastTapTime = -1f;
    }

    private void SetMode(MapMode mode)
    {
        currentMode = mode;
        IsMapLocked = (mode == MapMode.Locked);

        if (mapCanvasGroup != null)
        {
            mapCanvasGroup.alpha = mode switch
            {
                MapMode.Peek => peekAlpha,
                MapMode.Locked => lockedAlpha,
                _ => 0f
            };
        }

        if (!PauseManager.IsPaused)
        {
            Time.timeScale = IsMapLocked ? 0f : 1f;
        }
    }
}
