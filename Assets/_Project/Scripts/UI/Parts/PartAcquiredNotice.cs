using System.Collections;
using TMPro;
using UnityEngine;

public class PartAcquiredNotice : MonoBehaviour
{
    [Header("참조")]
    [SerializeField] private PartStealer partStealer;
    [SerializeField] private PartCatalog catalog;
    [SerializeField] private CanvasGroup group;
    [SerializeField] private TMP_Text label;

    [Header("표시 시간(초)")]
    [SerializeField] private float fadeInDuration = 0.3f;
    [SerializeField] private float holdDuration = 1.5f;
    [SerializeField] private float fadeOutDuration = 0.5f;

    private Coroutine routine;

    private void OnEnable()
    {
        group.alpha = 0f;
        partStealer.PartStolen += Show;
    }

    private void OnDisable()
    {
        partStealer.PartStolen -= Show;
        routine = null;
    }

    private void Show(PartType part)
    {
        label.text = $"{catalog.GetDisplayName(part)} 획득";

        if (routine != null) StopCoroutine(routine);
        routine = StartCoroutine(ShowRoutine());
    }

    private IEnumerator ShowRoutine()
    {
        yield return Fade(0f, 1f, fadeInDuration);
        yield return new WaitForSeconds(holdDuration);
        yield return Fade(1f, 0f, fadeOutDuration);
        routine = null;
    }

    private IEnumerator Fade(float from, float to, float duration)
    {
        for (float t = 0f; t < duration; t += Time.deltaTime)
        {
            group.alpha = Mathf.Lerp(from, to, t / duration);
            yield return null;
        }

        group.alpha = to;
    }
}
