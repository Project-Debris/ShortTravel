using System;
using UnityEngine;

public class Respawn : MonoBehaviour
{
    [Header("컴포넌트")]
    [SerializeField] private CameraController cameraController;
    [SerializeField] private Room[] rooms;
    [SerializeField] private SpawnPoint[] spawnPoints;//배열

    [Header("리스폰 지점")]
    [SerializeField] public string respawnPointID;
    [SerializeField] public int respawnRoomID;

    private void Awake()//초기값(새게임 시작)
    {
        respawnPointID = "Spawn_0";
        respawnRoomID = 0;
    }

    private SpawnPoint FindSpawnPoint(string id)
    {
        foreach (SpawnPoint point in spawnPoints)
        {
            if (point.spawnPointID == id)
            {
                return point;
            }
        }

        return null;
    }

    public void Save()
    {
        PlayerPrefs.SetString("RespawnPoint", respawnPointID);
    }
    public void Load()
    {
        respawnPointID = PlayerPrefs.GetString("RespawnPoint");
    }


    public void RespawnPlayer()
    {
        SpawnPoint sp = FindSpawnPoint(respawnPointID);

        transform.position= sp.transform.position;
        respawnRoomID = sp.roomID;

        if (rooms.Length != 0)
        {
            Room.Current.Exit();
            rooms[respawnRoomID].Enter();
            cameraController.SnapToTarget();
            rooms[respawnRoomID].RespawnEnemies();
        }
            
    }

    public void SetSpawnPoint(SpawnPoint spawnPoint)
    {
        respawnRoomID = spawnPoint.roomID;
        respawnPointID = spawnPoint.spawnPointID;
    }
}
