using UnityEngine;

public class StartingLine : DirectionTrigger
{
    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag != "Player") { return; }

        float dir_coll = base.GetCollisionDirection(other);

        // If the player crosses the finish line
        // If they're driving in the right direction validate the lap otherwise reset the checkpoint count
        if (dir_coll >= 0)
        {
            parent.ValidateLap();
        }
        else
        {
            parent.ResetCheckCount();
        }
    }
}
