using UnityEngine;
using UnityEngine.UIElements;

public class NewMonoBehaviourScript : MonoBehaviour, IHittable
{
    [Header("연결 설정")]
    [SerializeField] private ElevatorPlatform elevator;
    [Tooltip("체크하면 위층으로 호출, 해제하면 아래층으로 호출")]
    [SerializeField] private bool callToTop = false;

    [Header("핀 충돌 설정")]
    [SerializeField] private bool blocksPin = true;
    public bool BlocksPin => blocksPin;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (PinContact.TryGetSource(other, out var source))
        {
            OnHit(source);
        }
    }

    public void OnHit(AttackSource source)
    {
        if (source != AttackSource.Melee && source != AttackSource.PlayerPin) return;
        if (elevator == null) return;

        elevator.CallToFloor(callToTop);
    }
}
