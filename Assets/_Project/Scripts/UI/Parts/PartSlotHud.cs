using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PartSlotHud : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private PartSlot partSlot;
    [SerializeField] private PartCatalog catalog;
    [SerializeField] private RingGauge ring;
    [SerializeField] private Image icon;

    [Header("소진 상태에서 사용 시")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip misfireClip;
    [SerializeField] private float reactionDuration = 0.25f;
    [SerializeField] private float shakeDistance = 6f;
    [SerializeField] private Color reactionColor = new Color(1f, 0.45f, 0.4f, 1f);

    private RectTransform ringRect;
    private Vector2 ringRestPosition;
    private Coroutine reaction;

    private void Awake()
    {
        ringRect = ring.rectTransform;
        ringRestPosition = ringRect.anchoredPosition;
    }

    private void OnEnable()
    {
        partSlot.Changed += Refresh;
        partSlot.Misfired += OnMisfired;
        Refresh();
    }

    private void OnDisable()
    {
        partSlot.Changed -= Refresh;
        partSlot.Misfired -= OnMisfired;
        StopReaction();
    }

    private void Refresh()
    {
        StopReaction();

        bool equipped = partSlot.CurrentPart != PartType.None;
        icon.sprite = equipped ? catalog.GetIcon(partSlot.CurrentPart) : null;
        icon.enabled = icon.sprite != null;

        if (equipped && partSlot.MaxUses > 0)
            ring.SetValue((float)partSlot.RemainingUses / partSlot.MaxUses, partSlot.MaxUses);
        else
            ring.SetValue(0f);
    }

    private void OnMisfired()
    {
        if (audioSource != null && misfireClip != null) audioSource.PlayOneShot(misfireClip);

        StopReaction();
        reaction = StartCoroutine(ReactionRoutine());
    }

    private IEnumerator ReactionRoutine()
    {
        for (float t = 0f; t < reactionDuration; t += Time.deltaTime)
        {
            float progress = t / reactionDuration;
            float offset = Mathf.Sin(progress * Mathf.PI * 6f) * shakeDistance * (1f - progress);
            ringRect.anchoredPosition = ringRestPosition + Vector2.right * offset;
            ring.color = Color.Lerp(reactionColor, Color.white, progress);
            yield return null;
        }

        StopReaction();
    }

    private void StopReaction()
    {
        if (reaction != null) StopCoroutine(reaction);
        reaction = null;
        ringRect.anchoredPosition = ringRestPosition;
        ring.color = Color.white;
    }
}
