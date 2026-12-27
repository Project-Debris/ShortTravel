using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DischargeProbe : MonoBehaviour
{
    public enum Shape { FrontBox, TipCircle }
    public enum Phase { Idle, Windup, Active, Recovery }

    [SerializeField] private float cell = 1.5f;
    [SerializeField] private Shape shape = Shape.FrontBox;
    [SerializeField] private Vector2 boxSize = new Vector2(1.5f, 1f);
    [SerializeField] private float reach = 1f;
    [SerializeField] private float circleDiameter = 1f;
    [SerializeField] private LayerMask targetLayers;
    [SerializeField] private LayerMask wallLayers;

    [SerializeField] private int damage = 20;
    [SerializeField] private float knockbackForce = 3f;
    [SerializeField] private float windup = 0.15f;
    [SerializeField] private float activeTime = 0.10f;
    [SerializeField] private float recovery = 0.30f;
    [SerializeField] private float cooldown = 0.55f;

    [SerializeField] private Transform marker;

    public Phase Current { get; private set; }
    public bool IsBusy => Current != Phase.Idle;
    public bool CanFire => !IsBusy && Time.time >= readyAt;

    public event Action Discharged;

    private Collider2D body;
    private ContactFilter2D filter;
    private readonly List<Collider2D> hits = new List<Collider2D>();
    private readonly HashSet<GameObject> struck = new HashSet<GameObject>();
    private Vector2 dir = Vector2.right;
    private Vector2 tip;
    private float readyAt;
    private Coroutine routine;

    private void Awake()
    {
        body = GetComponent<Collider2D>();
        if (wallLayers.value == 0) wallLayers = LayerMask.GetMask("Ground");
        filter = new ContactFilter2D { useLayerMask = true, layerMask = targetLayers, useTriggers = true };
        if (marker != null) marker.gameObject.SetActive(false);
    }

    private void OnDisable() => Cancel(true);

    public bool TryFire(Vector2 aim)
    {
        if (!CanFire) return false;

        if (shape == Shape.FrontBox)
        {
            dir = aim.x < 0f ? Vector2.left : Vector2.right;
        }
        else
        {
            Vector2 start = body.bounds.center;
            Vector2 end = start + Vector2.ClampMagnitude(aim, reach * cell);
            RaycastHit2D wall = Physics2D.Linecast(start, end, wallLayers);
            tip = wall ? wall.point : end;
        }

        readyAt = Time.time + cooldown;
        routine = StartCoroutine(Run());
        return true;
    }

    public void Cancel(bool force = false)
    {
        if (!force && Current != Phase.Windup) return;

        if (Current == Phase.Windup) readyAt = 0f;
        if (routine != null) StopCoroutine(routine);
        routine = null;
        Current = Phase.Idle;
        if (marker != null) marker.gameObject.SetActive(false);
    }

    private IEnumerator Run()
    {
        Current = Phase.Windup;
        yield return new WaitForSeconds(windup);

        Current = Phase.Active;
        struck.Clear();
        Discharged?.Invoke();
        for (float t = 0f; t < activeTime; t += Time.deltaTime)
        {
            Strike();
            yield return null;
        }

        Current = Phase.Recovery;
        if (marker != null) marker.gameObject.SetActive(false);
        yield return new WaitForSeconds(recovery);

        Current = Phase.Idle;
        routine = null;
    }

    private void Strike()
    {
        Vector2 origin = GetArea(out Vector2 center, out Vector2 size);
        if (shape == Shape.FrontBox) Physics2D.OverlapBox(center, size, 0f, filter, hits);
        else Physics2D.OverlapCircle(center, size.x * 0.5f, filter, hits);

        StrikeHits(origin, true);
        StrikeHits(origin, false);
    }

    private void StrikeHits(Vector2 origin, bool terminals)
    {
        foreach (Collider2D col in hits)
        {
            Rigidbody2D rb = col.attachedRigidbody;
            GameObject target = rb != null ? rb.gameObject : col.gameObject;
            if (target == gameObject || struck.Contains(target)) continue;
            if (target.TryGetComponent(out IDischargeTarget terminal) != terminals) continue;
            if (Physics2D.Linecast(origin, col.ClosestPoint(origin), wallLayers)) continue;

            struck.Add(target);
            if (terminals)
            {
                terminal.Discharge();
                continue;
            }

            Vector2 push = shape == Shape.FrontBox ? dir : (Vector2)target.transform.position - tip;

            if (target.TryGetComponent(out EnemyHit enemy)) enemy.TakeHit(damage, push, knockbackForce);
            else if (target.TryGetComponent(out PlayerHit player)) player.TakeHit(damage, push, knockbackForce);
        }
    }

    private Vector2 GetArea(out Vector2 center, out Vector2 size)
    {
        if (shape == Shape.TipCircle)
        {
            size = Vector2.one * (circleDiameter * cell);
            center = tip;
            return tip;
        }

        Bounds bounds = body.bounds;
        Vector2 origin = bounds.center;
        size = boxSize * cell;
        center = origin + dir * (bounds.extents.x + size.x * 0.5f);
        return origin;
    }

    private void LateUpdate()
    {
        if (Current != Phase.Windup && Current != Phase.Active) return;
        if (marker == null) return;
        if (!marker.gameObject.activeSelf) marker.gameObject.SetActive(true);

        GetArea(out Vector2 center, out Vector2 size);
        Transform parent = marker.parent;
        Vector3 scale = parent != null ? parent.lossyScale : Vector3.one;
        marker.position = center;
        marker.localScale = new Vector3(size.x / scale.x, size.y / scale.y, 1f);
    }

    private void OnDrawGizmos()
    {
        if (!Application.isPlaying || !IsBusy) return;

        GetArea(out Vector2 center, out Vector2 size);
        Gizmos.color = Current == Phase.Windup ? Color.yellow : Current == Phase.Active ? Color.cyan : Color.gray;
        if (shape == Shape.FrontBox) Gizmos.DrawWireCube(center, size);
        else Gizmos.DrawWireSphere(center, size.x * 0.5f);
    }
}
