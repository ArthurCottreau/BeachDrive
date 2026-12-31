using System;
using UnityEngine;
using UnityEngine.Events;

public class LapManager : MonoBehaviour
{
    public int total_laps = 3;
    public UnityEvent onRaceFinished;
    public UnityEvent<String> onNewLap; // To update UI lap count

    private Checkpoint[] checkpoint_list;
    private int checkpoint_count;
    private int check_count = 0;
    private int lap_count = 1;

    private void Start()
    {
        checkpoint_list = GetComponentsInChildren<Checkpoint>();
        checkpoint_count = transform.childCount - 1; // Need to take into account the starting line
        onNewLap.Invoke(lap_count + "/" + total_laps); // To make sure max lap counts is correct (in case lap count isn't 3)
    }

    public void CheckCountAdd()
    {
        check_count += 1;
        Debug.Log(check_count + " out of " + checkpoint_count + " checkpoints finished !");
    }

    public void ValidateLap()
    {
        // If the player crossed all the checkpoints validate the lap and reset the checkpoint count
        if (check_count >= checkpoint_count)
        {
            lap_count += 1;
        }  

        ResetCheckCount();
        Debug.Log(lap_count + " laps done !");

        if (lap_count > total_laps)
        {
            onRaceFinished.Invoke();
            Debug.Log("Race finished");
        }
        else
        {
            onNewLap.Invoke(lap_count + "/" + total_laps);
        }
    }

    public void ResetCheckCount()
    {
        check_count = 0;
        foreach (var checkpoint in checkpoint_list)
        {
            checkpoint.is_validated = false;
        }
    }
}
