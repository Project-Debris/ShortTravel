using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D.IK;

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

    public static void Save() 
    {
        string data = string.Join(",", usedStations);
        PlayerPrefs.SetString("UsedStations", data);
    }
    public static void Load()
    {
        usedStations.Clear();

        string data = PlayerPrefs.GetString("UsedStations", "");

        if (string.IsNullOrEmpty(data))
            return;

        string[] ids = data.Split(',');

        foreach (string id in ids)
        {
            usedStations.Add(id);
        }
    }


    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetOnPlay()
    {
        usedStations.Clear();
    }
}
