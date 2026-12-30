using UnityEngine;

public enum PartType { None, Pin, Discharge }

public class PartSlot : MonoBehaviour
{
    public PartType CurrentPart { get; private set; }
    public int RemainingUses { get; private set; }
    [SerializeField] private PartType testPart = PartType.None;
    [SerializeField] private int testUses = 4;

    [SerializeField] private PlayerProjectile pinPrefab;
    [SerializeField] private float pinSpeed = 30.0f;
    [SerializeField] private int pinDamage = 10;

    private PlayerAttack attack;
    private PlayerHit hit;
    private Repair repair;
    private PartStealer stealer;
    private Health health;
    private SpriteRenderer sprite;
    private DischargeProbe probe;
    private PlayerInputActions input;

    private void Awake()
    {
        probe = GetComponent<DischargeProbe>();
        if (probe != null) probe.Discharged += ConsumeUse;
        attack = GetComponent<PlayerAttack>();
        hit = GetComponent<PlayerHit>();
        repair = GetComponent<Repair>();
        stealer = GetComponent<PartStealer>();
        health = GetComponent<Health>();
        sprite = GetComponent<SpriteRenderer>();
        input = new PlayerInputActions();
    }

    private void Start()
    {
        if (testPart != PartType.None) Equip(testPart, testUses);
    }

    private void OnEnable() => input.Player.Enable();
    private void OnDisable() => input.Player.Disable();

    private void OnDestroy()
    {
        if (probe != null) probe.Discharged -= ConsumeUse;
        input?.Dispose();
    }

    private void Update()
    {
        if (PauseManager.IsPaused || MapManager.IsMapLocked) return;

        if (probe != null && probe.Current == DischargeProbe.Phase.Windup && (hit.IsStunned || health.IsDead))
            probe.Cancel();

        if (CurrentPart == PartType.None || RemainingUses <= 0) return;

        if (input.Player.PartAttack.WasPressedThisFrame() && CanUsePart())
            UsePart();
    }

    public void Equip(PartType part, int maxUses)
    {
        CurrentPart = part;
        RemainingUses = maxUses;
    }

    private bool CanUsePart()
    {
        return !health.IsDead
            && !attack.IsAttacking
            && !hit.IsStunned
            && !repair.IsRepairing
            && (stealer == null || !stealer.IsHolding);
    }

    private void UsePart()
    {
        switch (CurrentPart)
        {
            case PartType.Pin:
                PlayerProjectile pin = Instantiate(pinPrefab, transform.position, Quaternion.identity);
                pin.Initialize(Facing, pinSpeed, pinDamage);
                break;

            case PartType.Discharge:
                if (probe != null) probe.TryFire(Facing);
                return;

            default:
                return;
        }

        ConsumeUse();
    }

    private void ConsumeUse()
    {
        if (RemainingUses <= 0) return;

        if (--RemainingUses == 0) RemovePart();
    }

    private Vector2 Facing => sprite.flipX ? Vector2.left : Vector2.right;

    public void RemovePart()
    {
        RemainingUses = 0;
        CurrentPart = PartType.None;
    }
}