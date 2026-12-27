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
        onDischarged.Invoke();
    }

    private void PowerOn()
    {
        IsPowered = true;
        onPowered.Invoke();
    }
}
