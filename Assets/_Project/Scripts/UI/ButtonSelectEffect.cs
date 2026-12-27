using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonSelectEffect : MonoBehaviour, ISelectHandler, IDeselectHandler
{
    [SerializeField] private GameObject checkMark;

    private void Awake()
    {
        if (checkMark != null) checkMark.SetActive(false);
    }

    private void OnDisable()
    {
        if (checkMark != null) checkMark.SetActive(false);
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (checkMark != null) checkMark.SetActive(true);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        if (checkMark != null) checkMark.SetActive(false);
    }
}