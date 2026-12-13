using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class RepairStation : MonoBehaviour
{
    [Header("컴포넌트")]
    public Health health;
    public RepairItemManager repairItemManager;
    public Respawn respawn;
    public Transform returnMarker;

    [Header("정비장치 ID")]
    public string stationID;


    private bool playerNearby = false;
   

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

    private void Update()
    {
        if (playerNearby && Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            UseStation();
        }
    }

    public void UseStation()
    {
        health.HealToMax();

        if (returnMarker != null)
        {
            respawn.SetSpawnPoint(returnMarker.position);
        }

        if (!RepairStationState.IsUsed(stationID))//첫번째 사용시에는 수리아이템 줌
        {
            repairItemManager.AddItem(3);
            RepairStationState.MarkUsed(stationID);
        }

        //진행상태 저장
    }
}