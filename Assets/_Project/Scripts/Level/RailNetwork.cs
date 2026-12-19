using System;
using UnityEngine;

public class RailNetwork : MonoBehaviour
{
    [Serializable] public struct HRail { public float y, xMin, xMax; }
    [Serializable] public struct VRail { public float x, yMin, yMax; }

    [SerializeField] private HRail[] horizontal = Array.Empty<HRail>();
    [SerializeField] private VRail[] vertical = Array.Empty<VRail>();
    [SerializeField] private Rect zone = new Rect(-12f, -6f, 24f, 12f);

    private Vector2 Origin => transform.position;

    public bool InZone(Vector2 point) => zone.Contains(point - Origin);

    public HRail NearestRail(Vector2 point)
    {
        Vector2 origin = Origin;
        Vector2 p = point - origin;
        HRail best = default;
        float bestDist = float.MaxValue;
        bool covered = false;

        foreach (HRail rail in horizontal)
        {
            bool covers = p.x >= rail.xMin && p.x <= rail.xMax;
            if (covered && !covers) continue;
            float dist = Mathf.Abs(p.y - rail.y);
            bool better = covers != covered ? covers
                : dist < bestDist - 0.0001f || (dist <= bestDist + 0.0001f && rail.y < best.y);
            if (!better) continue;

            best = rail;
            bestDist = dist;
            covered = covers;
        }

        return new HRail { y = best.y + origin.y, xMin = best.xMin + origin.x, xMax = best.xMax + origin.x };
    }

    public bool TryJunction(float x, float fromY, float toY, out float junctionX)
    {
        Vector2 o = Origin;
        float low = Mathf.Min(fromY, toY) - o.y - 0.001f, high = Mathf.Max(fromY, toY) - o.y + 0.001f;
        junctionX = 0f;
        float bestDist = float.MaxValue;

        foreach (VRail rail in vertical)
        {
            if (rail.yMin > low || rail.yMax < high) continue;
            float worldX = rail.x + o.x;
            float dist = Mathf.Abs(worldX - x);
            if (dist >= bestDist) continue;

            bestDist = dist;
            junctionX = worldX;
        }

        return bestDist < float.MaxValue;
    }

    private void OnDrawGizmos()
    {
        Vector3 o = transform.position;
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.6f);
        Gizmos.DrawWireCube(o + (Vector3)zone.center, zone.size);

        Gizmos.color = new Color(0.4f, 0.6f, 0.8f);
        foreach (HRail r in horizontal) Gizmos.DrawLine(o + new Vector3(r.xMin, r.y), o + new Vector3(r.xMax, r.y));
        foreach (VRail r in vertical) Gizmos.DrawLine(o + new Vector3(r.x, r.yMin), o + new Vector3(r.x, r.yMax));
    }
}
