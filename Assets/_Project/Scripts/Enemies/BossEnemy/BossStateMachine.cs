public abstract class BossState
{
    protected readonly BossEnemy owner;

    protected BossState(BossEnemy owner) => this.owner = owner;

    public virtual void Enter() { }
    public virtual void Tick(float dt) { }
    public virtual void Exit() { }
}

public class BossStateMachine
{
    public BossState Current { get; private set; }
    public float Elapsed { get; private set; }

    public void Change(BossState next)
    {
        Current?.Exit();
        Current = next;
        Elapsed = 0f;
        Current?.Enter();
    }

    public void Tick(float dt)
    {
        Elapsed += dt;
        Current?.Tick(dt);
    }
}