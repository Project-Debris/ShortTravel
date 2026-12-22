using System.Collections.Generic;
using UnityEngine;

public static class ElevatorState
{
    private static readonly Dictionary<string, bool> atBottomById = new Dictionary<string, bool>();

    public static bool TryGetAtBottom(string id, out bool isAtBottom)
    {
        if (string.IsNullOrEmpty(id))
        {
            isAtBottom = false;
            return false;
        }
        return atBottomById.TryGetValue(id, out isAtBottom);
    }

    public static void SetAtBottom(string id, bool isAtBottom)
    {
        if (!string.IsNullOrEmpty(id)) atBottomById[id] = isAtBottom;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay() => atBottomById.Clear();
}