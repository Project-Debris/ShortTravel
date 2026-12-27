using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class BossRoom : MonoBehaviour
{
    [Serializable]
    private class Side
    {
        public LockedDoor door;
        [Tooltip("이쪽으로 탈선했을 때 잔해가 남을 위치 (왼쪽: room.03). 비우면 문 앞에 남는다")]
        public Transform wreckPoint;
        [Tooltip("문이 부서진 상태로 전환. 재입장 복원 때도 호출된다")]
        public UnityEvent onBroken = new UnityEvent();
        [Tooltip("충돌 순간의 연출 (파괴 효과, 화면 흔들림, 엔딩 전환). 복원 때는 호출되지 않는다")]
        public UnityEvent onImpact = new UnityEvent();
    }

    [SerializeField] private BossEnemy boss;
    [SerializeField] private ChargeTerminal terminal;
    [SerializeField] private Side left = new Side();
    [SerializeField] private Side right = new Side();

    private PlayerHit protectedPlayer;

    private void Awake()
    {
        if (boss == null || terminal == null || left.door == null || right.door == null)
        {
            Debug.LogError($"{name}: boss, terminal, 양쪽 door를 모두 연결해야 합니다", this);
            enabled = false;
            return;
        }

        boss.Engaged += OnEngaged;
        boss.Defeated += OnDefeated;
        boss.ResetDone += OnReset;
        terminal.Charged += OnCharged;
    }

    private void OnDestroy()
    {
        if (boss != null)
        {
            boss.Engaged -= OnEngaged;
            boss.Defeated -= OnDefeated;
            boss.ResetDone -= OnReset;
        }
        if (terminal != null) terminal.Charged -= OnCharged;
    }

    private void OnDisable() => ReleasePlayer();

    private void OnEngaged()
    {
        left.door.Close();
        right.door.Close();
        terminal.ResetCharge();
        terminal.Armed = true;
    }

    private void OnReset()
    {
        terminal.Armed = false;
        terminal.ResetCharge();
        left.door.Open();
        right.door.Open();
    }

    private void OnCharged(int charge)
    {
        boss.SetCharge(charge);
        if (!terminal.IsFull) return;

        float leftX = left.door.GetComponent<Collider2D>().bounds.max.x;
        float rightX = right.door.GetComponent<Collider2D>().bounds.min.x;
        if (boss.TryOvercharge(leftX, rightX)) ProtectPlayer();
    }

    private void OnDefeated(BossDefeat defeat, bool restored)
    {
        terminal.Armed = false;

        if (defeat == BossDefeat.Collapsed)
        {
            left.door.Open();
            right.door.Open();
            return;
        }

        bool wentLeft = defeat == BossDefeat.DerailedLeft;
        Side hit = wentLeft ? left : right;
        Side opposite = wentLeft ? right : left;

        if (hit.wreckPoint != null) boss.PlaceWreck(hit.wreckPoint.position);
        hit.onBroken.Invoke();
        if (!restored) hit.onImpact.Invoke();

        opposite.door.Open();
        if (protectedPlayer != null) StartCoroutine(ReleaseWhenOpened(opposite.door));
    }

    private void ProtectPlayer()
    {
        GameObject player = GameObject.FindWithTag("Player");
        if (player == null || !player.TryGetComponent(out protectedPlayer)) return;
        protectedPlayer.DamageBlocked = true;
    }

    private IEnumerator ReleaseWhenOpened(LockedDoor door)
    {
        while (door.IsSliding) yield return null;
        ReleasePlayer();
    }

    private void ReleasePlayer()
    {
        if (protectedPlayer != null) protectedPlayer.DamageBlocked = false;
        protectedPlayer = null;
    }
}
