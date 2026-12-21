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

    private Collider2D doorCollider;
    private SpriteRenderer spriteRenderer;
    private Vector3 closedPosition;
    private int awakeFrame;


    public bool IsOpen { get; private set; }

    private void Awake()
    {
        closedPosition = transform.position;
        awakeFrame = Time.frameCount;
    }

    public void Open()
    {
        if (IsOpen) return;
        IsOpen = true;

        bool restoring = Time.frameCount - awakeFrame <= 1;

        if (restoring || openDuration <= 0f)
        {
            transform.position = OpenPosition;
    
        }
        else
        {
            StartCoroutine(SlideOpen());
        }
    }

    private Vector3 OpenPosition => closedPosition + Vector3.up * openHeight;

    private IEnumerator SlideOpen()
    {
        float t = 0f;
        while (t < openDuration)
        {
            t += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t / openDuration));
            transform.position = Vector3.Lerp(closedPosition, OpenPosition, k);
            yield return null;
        }

        transform.position = OpenPosition;
    }


}