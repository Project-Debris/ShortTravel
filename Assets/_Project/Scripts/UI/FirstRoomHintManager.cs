using UnityEngine;

public class FirstRoomHintManager : MonoBehaviour
{
    [Header("플레이어 연결")]
    [SerializeField] private Player player;

    [Header("도움말 UI")]
    [SerializeField] private CanvasGroup moveHintGroup;
    [SerializeField] private CanvasGroup jumpHintGroup;

    [Header("시간 및 페이드 설정")]
    [SerializeField] private float waitDuration = 5f;
    [SerializeField] private float fadeDuration = 0.8f;

    private float moveTimer;
    private bool moveCompleted;

    private float jumpTimer;
    private bool jumpCompleted;

    private void Awake()
    {
        if (moveHintGroup != null) moveHintGroup.alpha = 0f;
        if (jumpHintGroup != null) jumpHintGroup.alpha = 0f;
    }

    private void OnEnable()
    {
        if (player != null)
        {
            player.OnJumped += HandlePlayerJumped;
        }
    }

    private void OnDisable()
    {
        if (player != null)
        {
            player.OnJumped -= HandlePlayerJumped;
        }
    }

    private void Update()
    {
        UpdateFade(moveHintGroup, ShouldShowMoveHint());
        UpdateFade(jumpHintGroup, ShouldShowJumpHint());

        if (player == null || !player.CanControl) return;

        if (!moveCompleted)
        {
            if (Mathf.Abs(player.MoveInput) > 0.01f)
            {
                moveCompleted = true;
            }
            else
            {
                moveTimer += Time.deltaTime;
            }
        }

        if (!jumpCompleted)
        {
            jumpTimer += Time.deltaTime;
        }
    }

    private void HandlePlayerJumped()
    {
        jumpCompleted = true;
    }

    private bool ShouldShowMoveHint()
    {
        return !moveCompleted && moveTimer >= waitDuration;
    }

    private bool ShouldShowJumpHint()
    {
        return !jumpCompleted && jumpTimer >= waitDuration;
    }

    private void UpdateFade(CanvasGroup group, bool show)
    {
        if (group == null) return;

        float targetAlpha = show ? 1f : 0f;
        float speed = 1f / Mathf.Max(0.01f, fadeDuration);
        group.alpha = Mathf.MoveTowards(group.alpha, targetAlpha, speed * Time.deltaTime);
    }
}
