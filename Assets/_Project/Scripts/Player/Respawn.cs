using System;
using UnityEngine;

public class Respawn : MonoBehaviour
{
    [Header("컴포넌트")]
    [SerializeField] private CameraController cameraController;
    [SerializeField] private Room[] rooms;
    [Header("리스폰 지점")]
    [SerializeField] public Transform respawnPoint;
    [SerializeField] public int respawnRoomID;

    


    public void RespawnPlayer()
    {
        transform.position = respawnPoint.position;
        
        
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
        respawnPoint = spawnPoint.transform;
        respawnRoomID = spawnPoint.roomID;
    }
}
