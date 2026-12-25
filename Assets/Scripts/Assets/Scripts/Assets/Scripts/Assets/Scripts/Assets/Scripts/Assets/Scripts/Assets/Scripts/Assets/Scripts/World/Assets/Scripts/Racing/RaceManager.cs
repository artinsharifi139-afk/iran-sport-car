
using UnityEngine;

public class RaceManager : MonoBehaviour
{
    public float raceTime;
    public int reward = 1000000;

    private bool raceStarted;
    private bool raceFinished;

    public void StartRace()
    {
        if (raceStarted) return;

        raceTime = 0;
        raceStarted = true;
        raceFinished = false;

        Debug.Log("Race Started!");
    }

    void Update()
    {
        if (raceStarted && !raceFinished)
        {
            raceTime += Time.deltaTime;
        }
    }

    public void FinishRace()
    {
        if (!raceStarted || raceFinished) return;

        raceFinished = true;
        raceStarted = false;

        Debug.Log("Race Finished in " + raceTime + " seconds");
    }

    public void CancelRace()
    {
        raceStarted = false;
        raceFinished = false;
    }
}
