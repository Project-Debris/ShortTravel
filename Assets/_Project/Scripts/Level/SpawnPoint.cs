using UnityEngine;

public class SpawnPoint : MonoBehaviour
{
    [Header("스폰 설정")]
    public int roomID;
    public Transform spawnPosition;

    public Vector3 Position => spawnPosition.position;
}
