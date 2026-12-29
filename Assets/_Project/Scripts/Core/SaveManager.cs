using UnityEngine;

public class SaveManager : MonoBehaviour
{

    private void Awake()
    {
        if (PlayerPrefs.GetInt("LoadGame") == 1)//이어하기
        {
            Load();
        }
        else//새게임시작
        {
            Save();
            Load();
        }
    }
    [Header("컴포넌트")]
    public Respawn respawn;
    public RepairItemManager repairItemManager;
    public Health health;
    public void Save()
    {
        respawn.Save();
        PuzzleState.Save();
        RepairStationState.Save();
        repairItemManager.Save();


        PlayerPrefs.SetInt("HasSaveData", 1);

        PlayerPrefs.Save();
    }
    public void Load()
    {
        health.HealToMax();

        respawn.Load();
        PuzzleState.Load();
        RepairStationState.Load();
        repairItemManager.Load();

        respawn.RespawnPlayer();
    }
}
