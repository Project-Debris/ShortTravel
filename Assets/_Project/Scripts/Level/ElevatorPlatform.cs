using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

public class ElevatorPlatform : MonoBehaviour
{
    private Rigidbody2D rb;
    private Rigidbody2D playerRb;

    [Header("고유 식별자")]
    [SerializeField] private string puzzleId;

    [Header("초기 위치 설정")]
    [SerializeField] private bool startAtBottom = false;

    [Header("이동 지점 설정")]
    [SerializeField] private Transform topPoint;
    [SerializeField] private Transform bottomPoint;

    [Header("동작 설정")]
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float startDelay = 0.5f;

    public enum PlatformState { AtTop, Moving, AtBottom }
    private PlatformState currentState = PlatformState.AtTop;

    private Coroutine moveCoroutine;

    // puzzleId가 피어있으면 true
    // 그 밖엔 PuzzleState에서 값 가져오기
    private bool IsPower => string.IsNullOrEmpty(puzzleId) || PuzzleState.IsSolved(puzzleId);

    void Start()
    {
        LoadState();
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // 접촉면이 위인지 확인
            ContactPoint2D contact = collision.GetContact(0);
            if (contact.normal.y < -0.5f)
            {
                playerRb = collision.gameObject.GetComponent<Rigidbody2D>();

                if (!IsPower) return;

                // 정지해 있을 때만 출발
                if (currentState == PlatformState.AtTop)
                {
                    MoveToTarget(bottomPoint.position, PlatformState.AtBottom);
                }
                else if (currentState == PlatformState.AtBottom)
                {
                    MoveToTarget(topPoint.position, PlatformState.AtTop);
                }
            }
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerRb = null;
        }
    }

    public void CallToFloor(bool toTop)
    {
        if (!IsPower) return;

        // 이동 중 호출 시 리턴
        if (currentState == PlatformState.Moving) return;
        // 해당 층에 멈춰있으면 리턴
        if (toTop && currentState == PlatformState.AtTop) return;
        if (!toTop && currentState == PlatformState.AtBottom) return;

        Vector3 targetPos = toTop ? topPoint.position : bottomPoint.position;
        PlatformState arrivalState = toTop ? PlatformState.AtTop : PlatformState.AtBottom;

        MoveToTarget(targetPos, arrivalState);
    }

    private void MoveToTarget(Vector3 targetPos, PlatformState arrivalState)
    {
        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(MoveRoutine(targetPos, arrivalState));
    }

    private IEnumerator MoveRoutine(Vector3 targetPos, PlatformState arrivalState)
    {
        currentState = PlatformState.Moving;

        yield return new WaitForSeconds(startDelay);

        while (Vector3.Distance(transform.position, targetPos) > 0.02f)
        {
            Vector2 nextPos = Vector2.MoveTowards(rb.position, targetPos, speed * Time.fixedDeltaTime);
            rb.MovePosition(nextPos);
            yield return new WaitForFixedUpdate();
        }

        transform.position = targetPos;
        currentState = arrivalState;
        moveCoroutine = null;
        SaveState();
    }

    public void SaveState()
    {
        ElevatorState.SetAtBottom(puzzleId, currentState == PlatformState.AtBottom);
    }

    public void LoadState()
    {
        if (moveCoroutine != null) StopCoroutine(moveCoroutine);

        bool isAtBottom = ElevatorState.TryGetAtBottom(puzzleId, out bool saved) ? saved : startAtBottom;

        if (isAtBottom && bottomPoint != null)
        {
            transform.position = bottomPoint.position;
            currentState = PlatformState.AtBottom;
        }
        else if (topPoint != null)
        {
            transform.position = topPoint.position;
            currentState = PlatformState.AtTop;
        }
    }
}