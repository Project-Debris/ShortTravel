using System;
using UnityEngine;

[CreateAssetMenu(menuName = "ShortTravel/Part Catalog")]
public class PartCatalog : ScriptableObject
{
    [Serializable]
    private struct Entry
    {
        public PartType type;
        public string displayName;
        public Sprite icon;
    }

    [SerializeField] private Entry[] entries = Array.Empty<Entry>();

    public Sprite GetIcon(PartType type) => Find(type).icon;

    public string GetDisplayName(PartType type)
    {
        string displayName = Find(type).displayName;
        return string.IsNullOrEmpty(displayName) ? type.ToString() : displayName;
    }

    private Entry Find(PartType type)
    {
        foreach (Entry entry in entries)
            if (entry.type == type) return entry;

        return default;
    }
}
