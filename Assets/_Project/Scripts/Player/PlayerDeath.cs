using System.Collections;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    private Health playerHealth;
    private Respawn respawn;
    private RepairItemManager repairItemManager;
    private PartSlot partSlot;
    
    private void Awake()
    {
        playerHealth = GetComponent<Health>();
        respawn = GetComponent<Respawn>();
        repairItemManager = GetComponent<RepairItemManager>();
        partSlot = GetComponent<PartSlot>();

        playerHealth.OnDeath += PlayerDie;
    }

    public void PlayerDie()
    {
        StartCoroutine(DeathRoutine());
    }
    private IEnumerator DeathRoutine()
    {
        // 플레이어 조작 비활성화

        // 사망 애니메이션 재생
        yield return new WaitForSeconds(2f);

        respawn.RespawnPlayer();
        playerHealth.HealToMax();
        playerHealth.Revive();

        // 부활시, 다시 움직일 수 있도록 코드 추가
        Player player = GetComponent<Player>();
        PlayerAttack attack = GetComponent<PlayerAttack>();

        player.enabled = false;
        player.enabled = true;

        attack.enabled = false;
        attack.enabled = true;

        partSlot.RemovePart();
        repairItemManager.AddMaxItems();
    }
}
