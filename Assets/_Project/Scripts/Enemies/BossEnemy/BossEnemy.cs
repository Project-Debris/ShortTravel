using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public enum BossDefeat { Collapsed, DerailedLeft, DerailedRight }

[RequireComponent(typeof(DischargeProbe))]
public class BossEnemy : Enemy
{
    [SerializeField] private RailMover mover = new RailMover();
    [SerializeField] private float aimPause = 0.2f;
    [Tooltip("세로 레일에서 몸을 돌리는 속도 (도/초)")]
    [SerializeField] private float turnSpeed = 720f;

    [SerializeField] private int contactDamage = 20;
    [SerializeField] private float contactKnockback = 15f;

    [SerializeField] private float[] groggyAt = { 2f / 3f, 1f / 3f };
    [SerializeField] private float groggyDuration = 2f;

    [SerializeField] private GameObject summonPrefab;
    [SerializeField] private Transform[] summonPoints;
    [SerializeField] private int summonEvery = 3;
    [SerializeField] private int maxSummons = 1;

    [Header("AB13 충전 1회당 변화 (공격 속도는 그대로)")]
    [SerializeField, Min(0f)] private float speedPerCharge = 0.15f;
    [SerializeField, Min(0f)] private float brakeDistancePerCharge = 0.25f;

    [Header("격파 유지")]
    [SerializeField] private string defeatId = "boss0";

    [Header("이벤트 (연출 연결. 문은 BossRoom이 제어)")]
    [SerializeField] private UnityEvent onEngaged = new UnityEvent();
    [SerializeField] private UnityEvent onDefeated = new UnityEvent();
    [SerializeField] private UnityEvent onReset = new UnityEvent();
    [SerializeField] private UnityEvent onGroggy = new UnityEvent();
    [SerializeField] private UnityEvent onDerail = new UnityEvent();

    public event Action Engaged;
    public event Action<BossDefeat, bool> Defeated;
    public event Action ResetDone;

    private readonly BossStateMachine fsm = new BossStateMachine();
    private BossState idle, chase, aim, attack, groggy, derail, dead, reset;

    private readonly List<GameObject> summons = new List<GameObject>();
    private RailNetwork rails;
    private DischargeProbe probe;
    private SpriteRenderer spriteRenderer;
    private Collider2D body;
    private PlayerHit playerHit;
    private Health playerHealth;
    private Vector2 home;
    private bool homeFlipX;
    private float bodyAngle, halfWidth;
    private Color baseColor;
    private int playerMask;
    private int discharges, nextGroggy, nextSummonPoint;
    private bool contactHit;
    private bool overcharged, playerDied;
    private float derailLeftX, derailRightX;
    private BossDefeat defeat;
    private bool restored;

    public string StateName => fsm.Current?.GetType().Name;
    public bool IsDefeated => fsm.Current == dead;

    private bool Fighting => fsm.Current != null && fsm.Current != idle
        && fsm.Current != derail && fsm.Current != dead && fsm.Current != reset;
    private Vector2 ToPlayer => (Vector2)player.position - (Vector2)transform.position;

    protected override void Awake()
    {
        base.Awake();
        probe = GetComponent<DischargeProbe>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        body = GetComponent<Collider2D>();
        body.isTrigger = true;
        halfWidth = GetComponent<BoxCollider2D>().size.x * 0.5f * Mathf.Abs(transform.lossyScale.x);
        playerMask = LayerMask.GetMask("Player");
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.freezeRotation = false;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        baseColor = spriteRenderer.color;

        idle = new IdleState(this);
        chase = new ChaseState(this);
        aim = new AimState(this);
        attack = new AttackState(this);
        groggy = new GroggyState(this);
        derail = new DerailState(this);
        dead = new DeadState(this);
        reset = new ResetState(this);

        probe.Discharged += OnDischarged;
    }

    protected override void Start()
    {
        base.Start();
        if (player != null)
        {
            playerHit = player.GetComponent<PlayerHit>();
            playerHealth = player.GetComponent<Health>();
            if (playerHealth != null) playerHealth.OnDeath += OnPlayerDeath;
        }

        rails = FindRails();
        if (rails == null)
        {
            Debug.LogError($"{name}: RailNetwork 없음", this);
            enabled = false;
            return;
        }

        homeFlipX = spriteRenderer.flipX;
        home = transform.position;
        GoHome();
        home = mover.Position;

        restored = TryRestoreDefeat();
        fsm.Change(restored ? dead : idle);
    }

    private void OnDestroy()
    {
        if (probe != null) probe.Discharged -= OnDischarged;
        if (playerHealth != null) playerHealth.OnDeath -= OnPlayerDeath;
    }

    private RailNetwork FindRails()
    {
        RailNetwork network = GetComponentInParent<RailNetwork>();
        if (network != null) return network;

        foreach (RailNetwork candidate in FindObjectsByType<RailNetwork>(FindObjectsSortMode.None))
            if (candidate.InZone(transform.position)) return candidate;
        return null;
    }

    private void FixedUpdate()
    {
        if (Fighting)
        {
            if (overcharged) fsm.Change(derail);
            else if (health.IsDead) fsm.Change(dead);
            else if (playerDied) fsm.Change(reset);
            else if (CrossedGroggy()) fsm.Change(groggy);
        }

        fsm.Tick(Time.fixedDeltaTime);
        rb.MoveRotation(Mathf.MoveTowardsAngle(rb.rotation, bodyAngle, turnSpeed * Time.fixedDeltaTime));
    }

    private void GoHome()
    {
        bool vertical = mover.InitOnVertical(rails, home);
        SetPose(mover.Position, vertical ? AngleFor(-1f) : 0f);
    }

    private void SetPose(Vector2 position, float angle)
    {
        bodyAngle = angle;
        rb.position = position;
        rb.rotation = angle;
        transform.SetPositionAndRotation(position, Quaternion.Euler(0f, 0f, angle));
    }

    private float AngleFor(float climbDir) => 90f * climbDir * (spriteRenderer.flipX ? -1f : 1f);

    private bool CrossedGroggy()
    {
        bool crossed = false;
        while (nextGroggy < groggyAt.Length && health.CurrentHealth <= health.MaxHealth * groggyAt[nextGroggy])
        {
            nextGroggy++;
            crossed = true;
        }
        return crossed;
    }

    private void OnPlayerDeath()
    {
        if (Fighting) playerDied = true;
    }

    public void SetCharge(int charge) =>
        mover.SetScale(1f + speedPerCharge * charge, 1f / (1f + brakeDistancePerCharge * charge));

    public bool TryOvercharge(float leftDoorX, float rightDoorX)
    {
        if (!Fighting || overcharged) return false;

        derailLeftX = leftDoorX + halfWidth;
        derailRightX = rightDoorX - halfWidth;
        overcharged = true;
        return true;
    }

    public void PlaceWreck(Vector2 position) => SetPose(position, 0f);

    private string DerailId(BossDefeat side) =>
        string.IsNullOrEmpty(defeatId) ? null : $"{defeatId}.{side}";

    private bool TryRestoreDefeat()
    {
        if (!PuzzleState.IsSolved(defeatId)) return false;

        if (PuzzleState.IsSolved(DerailId(BossDefeat.DerailedLeft))) defeat = BossDefeat.DerailedLeft;
        else if (PuzzleState.IsSolved(DerailId(BossDefeat.DerailedRight))) defeat = BossDefeat.DerailedRight;
        return true;
    }

    private void OnDischarged()
    {
        if (summonPrefab == null || discharges++ % Mathf.Max(1, summonEvery) != 0) return;

        summons.RemoveAll(s => s == null || (s.TryGetComponent(out Health h) && h.IsDead));
        if (summons.Count >= maxSummons) return;

        Transform point = summonPoints != null && summonPoints.Length > 0
            ? summonPoints[nextSummonPoint++ % summonPoints.Length]
            : transform;
        summons.Add(Instantiate(summonPrefab, point.position, Quaternion.identity, transform.parent));
    }

    private void ClearSummons()
    {
        foreach (GameObject summon in summons)
            if (summon != null) Destroy(summon);
        summons.Clear();
    }

    private void Move()
    {
        mover.Tick(Time.fixedDeltaTime);
        rb.MovePosition(mover.Position);
        if (mover.VelocityX != 0f) spriteRenderer.flipX = mover.VelocityX < 0f;
        bodyAngle = mover.ClimbDir != 0f ? AngleFor(mover.ClimbDir) : 0f;
    }

    private void TryContact()
    {
        if (contactHit || !mover.IsDashing || playerHit == null) return;

        Bounds b = body.bounds;
        if (!Physics2D.OverlapBox(b.center, b.size, 0f, playerMask)) return;

        contactHit = true;
        playerHit.TakeHit(contactDamage, new Vector2(Mathf.Sign(mover.VelocityX), 0f), contactKnockback);
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying || !mover.IsMoving) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, mover.Target);
        Gizmos.DrawWireSphere(mover.Target, 0.3f);
    }

    private sealed class IdleState : BossState
    {
        public IdleState(BossEnemy o) : base(o) { }

        public override void Tick(float dt)
        {
            if (owner.player == null || !owner.rails.InZone(owner.player.position)) return;
            if (owner.playerHealth != null && owner.playerHealth.IsDead) return;

            owner.playerDied = false;
            owner.onEngaged.Invoke();
            owner.Engaged?.Invoke();
            owner.fsm.Change(owner.chase);
        }
    }

    private sealed class ChaseState : BossState
    {
        public ChaseState(BossEnemy o) : base(o) { }

        public override void Enter()
        {
            owner.contactHit = false;
            owner.mover.MoveTo(owner.player.position);
        }

        public override void Tick(float dt)
        {
            owner.Move();
            owner.TryContact();
            if (!owner.mover.IsMoving) owner.fsm.Change(owner.aim);
        }
    }

    private sealed class AimState : BossState
    {
        public AimState(BossEnemy o) : base(o) { }

        public override void Tick(float dt)
        {
            if (owner.fsm.Elapsed < owner.aimPause) return;

            Vector2 toPlayer = owner.ToPlayer;
            if (!owner.probe.TryFire(toPlayer)) return;

            if (toPlayer.x != 0f) owner.spriteRenderer.flipX = toPlayer.x < 0f;
            owner.fsm.Change(owner.attack);
        }
    }

    private sealed class AttackState : BossState
    {
        public AttackState(BossEnemy o) : base(o) { }

        public override void Tick(float dt)
        {
            if (!owner.probe.IsBusy) owner.fsm.Change(owner.chase);
        }
    }

    private sealed class GroggyState : BossState
    {
        public GroggyState(BossEnemy o) : base(o) { }

        public override void Enter()
        {
            owner.probe.Cancel(true);
            owner.mover.Stop();
            owner.onGroggy.Invoke();
        }

        public override void Tick(float dt)
        {
            if (owner.fsm.Elapsed >= owner.groggyDuration) owner.fsm.Change(owner.chase);
        }
    }

    private sealed class DerailState : BossState
    {
        public DerailState(BossEnemy o) : base(o) { }

        public override void Enter()
        {
            owner.probe.Cancel(true);
            owner.ClearSummons();
            owner.body.enabled = false;

            float facing = owner.spriteRenderer.flipX ? -1f : 1f;
            float dir = owner.mover.Derail(facing, owner.derailLeftX, owner.derailRightX);
            owner.defeat = dir < 0f ? BossDefeat.DerailedLeft : BossDefeat.DerailedRight;

            PuzzleState.MarkSolved(owner.defeatId);
            PuzzleState.MarkSolved(owner.DerailId(owner.defeat));
            owner.onDerail.Invoke();
        }

        public override void Tick(float dt)
        {
            if (owner.mover.IsMoving) owner.Move();
            else owner.fsm.Change(owner.dead);
        }
    }

    private sealed class DeadState : BossState
    {
        public DeadState(BossEnemy o) : base(o) { }

        public override void Enter()
        {
            owner.probe.Cancel(true);
            owner.mover.Stop();
            owner.ClearSummons();
            owner.body.enabled = false;
            owner.spriteRenderer.color = owner.baseColor * new Color(0.35f, 0.35f, 0.35f, 1f);
            PuzzleState.MarkSolved(owner.defeatId);
            owner.onDefeated.Invoke();
            owner.Defeated?.Invoke(owner.defeat, owner.restored);
        }
    }

    private sealed class ResetState : BossState
    {
        public ResetState(BossEnemy o) : base(o) { }

        public override void Enter()
        {
            owner.probe.Cancel(true);
            owner.mover.Stop();
        }

        public override void Tick(float dt)
        {
            if (owner.playerHealth != null && owner.playerHealth.IsDead) return;

            owner.ClearSummons();
            owner.health.HealToMax();
            owner.nextGroggy = 0;
            owner.discharges = 0;
            owner.nextSummonPoint = 0;
            owner.spriteRenderer.color = owner.baseColor;
            owner.spriteRenderer.flipX = owner.homeFlipX;
            owner.GoHome();
            owner.playerDied = false;
            owner.onReset.Invoke();
            owner.ResetDone?.Invoke();
            owner.fsm.Change(owner.idle);
        }
    }
}