using System;
using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class ChargeTerminal : MonoBehaviour, IDischargeTarget
{
    [SerializeField, Min(1)] private int limit = 4;

    [Header("이벤트 (표시·연출 연결)")]
    [SerializeField] private UnityEvent<int> onChargeChanged = new UnityEvent<int>();
    [SerializeField] private UnityEvent onFull = new UnityEvent();

    public int Charge { get; private set; }
    public bool IsFull => Charge >= limit;
    public bool Armed { get; set; }

    public event Action<int> Charged;

    public void Discharge()
    {
        if (!Armed || IsFull) return;

        Charge++;
        Charged?.Invoke(Charge);
        onChargeChanged.Invoke(Charge);
        if (IsFull) onFull.Invoke();
    }

    public void ResetCharge()
    {
        Charge = 0;
        onChargeChanged.Invoke(Charge);
    }
}
