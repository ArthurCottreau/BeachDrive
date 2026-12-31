using UnityEngine;
using UnityEngine.Events;

public class Checkpoint : DirectionTrigger
{
    [System.NonSerialized] public bool is_validated = false;

    private void OnTriggerExit(Collider other)
    {
        if (is_validated == true) { return; }
        if (!other.CompareTag("Player")) { return; }

        // TODO: Use 'GetCollisionDirection' to show the player they're driving in the wrong direction

        // Sets player respawn position
        other.GetComponent<Player>().respawn_point = respawn_location;

        parent.CheckCountAdd();
        is_validated = true;
    }
}
