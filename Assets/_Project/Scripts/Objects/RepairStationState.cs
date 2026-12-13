using System.Collections.Generic;
using UnityEngine;

public static class RepairStationState
{
    private static readonly HashSet<string> usedStations = new HashSet<string>();


    public static bool IsUsed(string id)
    {
        return !string.IsNullOrEmpty(id) && usedStations.Contains(id);
    }

    public static void MarkUsed(string id)
    {
        if (!string.IsNullOrEmpty(id))
            usedStations.Add(id);
    }



    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        usedStations.Clear();
    }
}
