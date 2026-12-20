using UnityEngine;

public enum ProbeEnemyState { Idle, Chase, Aim, Attack, Return, Stunned, Dead }

[RequireComponent(typeof(DischargeProbe))]
public class ProbeEnemy : Enemy
{
    [SerializeField] private RailMover mover = new RailMover();
    [SerializeField] private float aimPause = 0.2f;

    private ProbeEnemyState state;
    private float timer;
    private Vector2 home;
    private RailNetwork rails;
    private DischargeProbe probe;
    private PartSteal steal;
    private SpriteRenderer sprite;

    public ProbeEnemyState State => state;

    protected override void Awake()
    {
        base.Awake();
        probe = GetComponent<DischargeProbe>();
        steal = GetComponent<PartSteal>();
        sprite = GetComponent<SpriteRenderer>();
        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    protected override void Start()
    {
        base.Start();
        rails = GetComponentInParent<RailNetwork>();
        if (rails == null)
        {
            foreach (RailNetwork network in FindObjectsByType<RailNetwork>(FindObjectsSortMode.None))
                if (network.InZone(transform.position)) { rails = network; break; }
        }

        if (rails == null)
        {
            Debug.LogError($"{name}: RailNetwork 없음", this);
            enabled = false;
            return;
        }

        home = mover.Init(rails, transform.position);
        transform.position = home;
    }

    private void FixedUpdate()
    {
        if (state == ProbeEnemyState.Dead) return;

        if (health.IsDead)
        {
            Die();
            return;
        }

        if (hit.IsStunned)
        {
            if (state == ProbeEnemyState.Stunned) return;
            probe.Cancel();
            SetState(ProbeEnemyState.Stunned);
            return;
        }

        bool engaged = player != null && rails.InZone(player.position);

        switch (state)
        {
            case ProbeEnemyState.Idle:
                if (engaged) Chase();
                break;

            case ProbeEnemyState.Chase:
                if (!engaged) Return();
                else if (Move()) SetState(ProbeEnemyState.Aim);
                break;

            case ProbeEnemyState.Aim:
                if (!engaged) Return();
                else
                {
                    timer += Time.fixedDeltaTime;
                    if (timer >= aimPause && probe.CanFire) TryAttack();
                }
                break;

            case ProbeEnemyState.Attack:
                if (!engaged && probe.Current == DischargeProbe.Phase.Windup)
                {
                    probe.Cancel();
                    Return();
                }
                else if (!probe.IsBusy) Resume(engaged);
                break;

            case ProbeEnemyState.Return:
                if (engaged) Chase();
                else if (Move()) SetState(ProbeEnemyState.Idle);
                break;

            case ProbeEnemyState.Stunned:

                if (probe.IsBusy) SetState(ProbeEnemyState.Attack);
                else Resume(engaged);
                break;
        }
    }

    private void Chase()
    {
        mover.MoveTo(player.position);
        SetState(ProbeEnemyState.Chase);
    }

    private void Return()
    {
        mover.MoveTo(home);
        SetState(ProbeEnemyState.Return);
    }

    private void Resume(bool engaged)
    {
        if (engaged) Chase();
        else Return();
    }

    private void TryAttack()
    {
        Vector2 aim = (Vector2)player.position - (Vector2)transform.position;
        if (!probe.TryFire(aim)) return;

        if (aim.x != 0f) sprite.flipX = aim.x < 0f;
        SetState(ProbeEnemyState.Attack);
    }

    private bool Move()
    {
        mover.Tick(Time.fixedDeltaTime);
        rb.MovePosition(mover.Position);
        if (mover.VelocityX != 0f) sprite.flipX = mover.VelocityX < 0f;
        return !mover.IsMoving;
    }

    private void Die()
    {
        SetState(ProbeEnemyState.Dead);
        probe.Cancel(true);
        mover.Stop();
        if (steal != null) steal.BeginSteal();
    }

    private void SetState(ProbeEnemyState next)
    {
        state = next;
        timer = 0f;
    }

    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying || !mover.IsMoving) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, mover.Target);
        Gizmos.DrawWireSphere(mover.Target, 0.15f);
    }
}
