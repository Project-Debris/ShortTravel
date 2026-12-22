using System.Collections;
using UnityEngine;

public class ElevatorPlatform : MonoBehaviour
{
    private Rigidbody2D rb;
    private Rigidbody2D playerRb;

    [Header("고유 식별자")]
    [SerializeField] private string puzzleId;

    [Header("이동 지점 설정")]
    [SerializeField] private Transform topPoint;
    [SerializeField] private Transform bottomPoint;

    [Header("동작 설정")]
    [SerializeField] private float speed = 2.5f;
    [SerializeField] private float startDelay = 0.5f;

    public enum ElevatorState { AtTop, Moving, AtBottom }
    private ElevatorState currentState = ElevatorState.AtTop;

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
                if (currentState == ElevatorState.AtTop)
                {
                    StartCoroutine(MoveRoutine(bottomPoint.position, ElevatorState.AtBottom));
                }
                else if (currentState == ElevatorState.AtBottom)
                {
                    StartCoroutine(MoveRoutine(topPoint.position, ElevatorState.AtTop));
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

        // 해당 층에 멈춰있으면 리턴
        if (toTop && currentState == ElevatorState.AtTop) return;
        if (!toTop && currentState == ElevatorState.AtBottom) return;

        if (moveCoroutine != null) StopCoroutine(moveCoroutine);

        Vector3 targetPos = toTop ? topPoint.position : bottomPoint.position;
        ElevatorState arrivalState = toTop ? ElevatorState.AtTop : ElevatorState.AtBottom;

        MoveToTarget(targetPos, arrivalState);
    }

    private void MoveToTarget(Vector3 targetPos, ElevatorState arrivalState)
    {
        if (moveCoroutine != null) StopCoroutine(moveCoroutine);
        moveCoroutine = StartCoroutine(MoveRoutine(targetPos, arrivalState));
    }

    private IEnumerator MoveRoutine(Vector3 targetPos, ElevatorState arrivalState)
    {
        currentState = ElevatorState.Moving;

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
    }

    public void SaveState()
    {

    }

    public void LoadState()
    {

    }
}