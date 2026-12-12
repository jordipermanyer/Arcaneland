using UnityEngine;

/// <summary>
/// Zona de proximidad de una puerta de nivel. La crea MerchantDoorAnnouncer en tiempo de
/// ejecución y solo reenvía la entrada/salida del jugador al mercader.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class DoorHintZone : MonoBehaviour
{
    private MerchantDoorAnnouncer announcer;
    private int level;
    private int playerCollidersInside; // el jugador puede tener varios colliders

    public void Init(MerchantDoorAnnouncer owner, int doorLevel)
    {
        announcer = owner;
        level = doorLevel;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (announcer == null || !other.CompareTag("Player")) return;

        if (playerCollidersInside++ == 0)
            announcer.OnPlayerApproachDoor(level);
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (announcer == null || !other.CompareTag("Player")) return;

        playerCollidersInside = Mathf.Max(0, playerCollidersInside - 1);
        if (playerCollidersInside == 0)
            announcer.OnPlayerLeaveDoor(level);
    }
}
