using System;
using UnityEngine;

[Serializable]
public class RailMover
{
    [SerializeField] private float cell = 1.5f;
    [SerializeField] private float junctionSpeed = 5f;
    [SerializeField] private float verticalSpeed = 5f;
    [SerializeField] private float dashSpeed = 50f;
    [SerializeField] private float acceleration = 50f;
    [SerializeField] private float brakeDecel = 100f;


    [SerializeField] private float brakeEstimate = 1.25f;
    [SerializeField] private float reboundRatio = 0.75f;
    [SerializeField] private Vector2 reboundSpeedRange = new Vector2(4.25f, 7.5f);
    [SerializeField] private float reboundDecel = 27.5f;

    private enum Leg { None, ToJunction, Climb, Dash, Rebound }

    private RailNetwork rails;
    private Leg leg;
    private RailNetwork.HRail rail;
    private float end;
    private float junctionX, dir;
    private bool braking;

    public Vector2 Position { get; private set; }
    public float VelocityX { get; private set; }
    public bool IsMoving => leg != Leg.None;
    public bool IsDashing => leg == Leg.Dash; // 목표 높이에서 목표 X로 향하는 공격 돌진 (보스 접촉 피해)
    public Vector2 Target { get; private set; }

    public Vector2 Init(RailNetwork network, Vector2 start)
    {
        rails = network;
        Position = Snap(start);
        Stop();
        return Position;
    }

    private Vector2 Snap(Vector2 point)
    {
        rail = rails.NearestRail(point);
        return new Vector2(Mathf.Clamp(point.x, rail.xMin, rail.xMax), rail.y);
    }

    public void MoveTo(Vector2 point)
    {
        Target = Snap(point);
        VelocityX = 0f;

        if (Mathf.Approximately(Position.y, Target.y)) StartDash();
        else leg = rails.TryJunction(Position.x, Position.y, Target.y, out junctionX) ? Leg.ToJunction : Leg.None;
    }

    public void Stop()
    {
        leg = Leg.None;
        VelocityX = 0f;
    }

    public void Tick(float dt)
    {
        Vector2 p = Position;
        switch (leg)
        {
            case Leg.ToJunction:
                float x = Mathf.MoveTowards(p.x, junctionX, junctionSpeed * cell * dt);
                VelocityX = (x - p.x) / dt;
                p.x = x;
                if (x == junctionX) { VelocityX = 0f; leg = Leg.Climb; }
                break;

            case Leg.Climb:
                p.y = Mathf.MoveTowards(p.y, Target.y, verticalSpeed * cell * dt);
                Position = p;
                if (p.y == Target.y) StartDash();
                return;

            case Leg.Dash:
                p.x = Dash(p.x, dt);
                break;

            case Leg.Rebound:
                float speed = Mathf.Max(0f, Mathf.Abs(VelocityX) - reboundDecel * cell * dt);
                VelocityX = Mathf.Sign(VelocityX) * speed;
                p.x += VelocityX * dt;
                if (speed == 0f) Stop();
                break;
        }
        Position = p;
    }

    private void StartDash()
    {
        braking = false;
        dir = Mathf.Sign(Target.x - Position.x);
        end = dir > 0f ? rail.xMax : rail.xMin;
        if (Mathf.Approximately(Position.x, Target.x)) Stop();
        else leg = Leg.Dash;
    }

    private float Dash(float x, float dt)
    {
        float speed = Mathf.Abs(VelocityX);
        float brake = brakeDecel * cell;
        if (!braking && (Target.x - x) * dir <= speed * speed / (2f * brake * brakeEstimate)) braking = true;

        speed = braking
            ? Mathf.Max(0f, speed - brake * dt)
            : Mathf.Min(dashSpeed * cell, speed + acceleration * cell * dt);
        x += dir * speed * dt;
        VelocityX = dir * speed;

        if ((x - end) * dir >= 0f)
        {
            float rebound = Mathf.Clamp(speed * reboundRatio, reboundSpeedRange.x * cell, reboundSpeedRange.y * cell);
            VelocityX = -dir * rebound;
            leg = Leg.Rebound;
            return end;
        }

        if (braking && speed == 0f) Stop();
        return x;
    }
}
