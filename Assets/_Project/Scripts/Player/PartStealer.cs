using System;
using UnityEngine;

public class PartStealer : MonoBehaviour
{
    [Header("탈취")]
    [SerializeField] private float stealRange = 1.5f;
    [SerializeField] private float holdDuration = 0.5f;
    [SerializeField] private LayerMask corpseLayer;

    private Player player;
    private Repair repair;
    private PlayerAttack playerAttack;
    private PlayerHit playerHit;
    private PartSlot partSlot;
    private Health health;
    private PlayerInputActions inputActions;

    private PartSteal target;
    private bool isHolding;
    public bool IsHolding => isHolding;
    private float holdTimer;
    public float HoldProgress => isHolding ? Mathf.Clamp01(holdTimer / holdDuration) : 0f;

    public event Action<PartType> PartStolen;

    private void Awake()
    {
        player = GetComponent<Player>();
        playerAttack = GetComponent<PlayerAttack>();
        playerHit = GetComponent<PlayerHit>();
        partSlot = GetComponent<PartSlot>();
        health = GetComponent<Health>();
        repair = GetComponent<Repair>();
        inputActions = new PlayerInputActions();
    }

    private void OnEnable() => inputActions.Player.Enable();
    private void OnDisable() => inputActions.Player.Disable();

    private void Update()
    {
        if (isHolding)
        {
            Hold();
            return;
        }

        SetTarget(FindNearestCorpse());

        if (inputActions.Player.PartSteal.WasPressedThisFrame() && CanStartHold())
            StartHold();
    }

    private bool CanStartHold()
    {
        return target != null
            && player.IsGrounded
            && !playerAttack.IsAttacking
            && !playerHit.IsStunned
            && !repair.IsRepairing;
    }

    private void StartHold()
    {
        isHolding = true;
        holdTimer = 0f;
    }

    private void Hold()
    {
        if (ShouldCancelHold())
        {
            isHolding = false;
            return;
        }

        holdTimer += Time.deltaTime;
        if (holdTimer >= holdDuration) CompleteSteal();
    }

    private bool ShouldCancelHold()
    {
        return target == null
            || !target.CanSteal()
            || !inputActions.Player.PartSteal.IsPressed()
            || health.IsDead
            || player.MoveInput != 0f
            || playerHit.IsStunned;
    }

    private void CompleteSteal()
    {
        isHolding = false;
        PartType stolenPart = target.PartType;
        partSlot.Equip(stolenPart, target.MaxUses);
        target.CompleteSteal();
        SetTarget(null);
        PartStolen?.Invoke(stolenPart);
    }

    private PartSteal FindNearestCorpse()
    {
        PartSteal nearest = null;
        float nearestSqrDistance = float.MaxValue;

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(transform.position, stealRange, corpseLayer))
        {
            if (!hit.TryGetComponent(out PartSteal corpse) || !corpse.CanSteal()) continue;

            float sqrDistance = ((Vector2)(corpse.transform.position - transform.position)).sqrMagnitude;
            bool isCloser = sqrDistance < nearestSqrDistance;
            bool isTieWithCurrent = Mathf.Approximately(sqrDistance, nearestSqrDistance) && corpse == target;

            if (isCloser || isTieWithCurrent)
            {
                nearest = corpse;
                nearestSqrDistance = sqrDistance;
            }
        }

        return nearest;
    }

    private void SetTarget(PartSteal next)
    {
        if (next == target) return;

        if (target != null) target.ShowPrompt(false);
        target = next;
        if (target != null) target.ShowPrompt(true);
    }
}