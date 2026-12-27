using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class PowerTerminal : MonoBehaviour, IDischargeTarget
{
    [SerializeField] private string puzzleId;
    [SerializeField] private UnityEvent onPowered;
    [SerializeField] private UnityEvent onDischarged;

    public bool IsPowered { get; private set; }

    private void Start()
    {
        if (!IsPowered && PuzzleState.IsSolved(puzzleId)) PowerOn();
    }

    public void Discharge()
    {
        if (!IsPowered)
        {
            PuzzleState.MarkSolved(puzzleId);
            PowerOn();
        }
        Debug.Log("Discharge");
        onDischarged.Invoke();
    }

    private void PowerOn()
    {
        Debug.Log("Power On");
        IsPowered = true;
        onPowered.Invoke();
    }
}
