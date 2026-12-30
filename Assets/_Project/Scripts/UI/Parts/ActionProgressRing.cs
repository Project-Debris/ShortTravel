using UnityEngine;

public class ActionProgressRing : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private PartStealer partStealer;
    [SerializeField] private RingGauge ring;

    [Header("위치")]
    [SerializeField] private Vector3 worldOffset = new Vector3(0f, 1.4f, 0f);

    private Camera worldCamera;
    private RectTransform canvasRect;
    private Canvas canvas;

    private void Awake()
    {
        worldCamera = Camera.main;
        canvas = ring.canvas.rootCanvas;
        canvasRect = (RectTransform)canvas.transform;
        ring.enabled = false;
    }

    private void LateUpdate()
    {
        bool active = partStealer.IsHolding;
        ring.enabled = active;
        if (!active) return;

        ring.SetValue(partStealer.HoldProgress);
        Follow(partStealer.transform.position + worldOffset);
    }

    private void Follow(Vector3 worldPosition)
    {
        Vector2 screen = worldCamera.WorldToScreenPoint(worldPosition);
        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        if (RectTransformUtility.ScreenPointToWorldPointInRectangle(canvasRect, screen, uiCamera, out Vector3 point))
            ring.rectTransform.position = point;
    }
}
