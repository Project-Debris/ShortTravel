using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class LockedDoor : MonoBehaviour
{
    [Header("열림 이동")]
    [Tooltip("열릴 때 위로 올라가는 정도")]
    [SerializeField] private float openHeight = 3f;
    [Tooltip("다 올라가는 데 걸리는 시간")]
    [SerializeField] private float openDuration = 0.5f;
    [Tooltip("열린 채로 시작 (보스방 문: 전투 시작 시 Close)")]
    [SerializeField] private bool startOpen;

    private Vector3 closedPosition;
    private int awakeFrame;
    private Coroutine slide;

    public bool IsOpen { get; private set; }
    public bool IsSliding => slide != null;

    private void Awake()
    {
        closedPosition = transform.position;
        awakeFrame = Time.frameCount;

        if (startOpen)
        {
            IsOpen = true;
            transform.position = OpenPosition;
        }
    }

    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;

        bool restoring = Time.frameCount - awakeFrame <= 1;
        SlideTo(OpenPosition, restoring);
    }

    public void Close()
    {
        if (!IsOpen) return;
        IsOpen = false;
        SlideTo(closedPosition, false);
    }

    private Vector3 OpenPosition => closedPosition + Vector3.up * openHeight;

    private void SlideTo(Vector3 to, bool instant)
    {
        if (slide != null) StopCoroutine(slide);
        slide = null;

        if (instant || openDuration <= 0f) transform.position = to;
        else slide = StartCoroutine(Slide(transform.position, to));
    }

    private IEnumerator Slide(Vector3 from, Vector3 to)
    {
        float t = 0f;
        while (t < openDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / openDuration));
            transform.position = Vector3.Lerp(from, to, k);
            yield return null;
        }

        transform.position = to;
        slide = null;
    }
}
