
using UnityEngine;

public class DriftRaceManager : MonoBehaviour
{
    public DriftSystem driftSystem;
    public int targetScore = 10000;
    public int reward = 15000;

    private PlayerEconomy economy;
    private bool raceActive = false;
    private bool finished = false;

    void Start()
    {
        economy = FindFirstObjectByType<PlayerEconomy>();
    }

    public void StartDriftRace()
    {
        if (driftSystem == null) return;

        driftSystem.ResetScore();
        raceActive = true;
        finished = false;
    }

    void Update()
    {
        if (!raceActive || finished || driftSystem == null)
            return;

        if (driftSystem.driftScore >= targetScore)
        {
            finished = true;
            raceActive = false;

            if (economy != null)
                economy.EarnMoney(reward);

            Debug.Log("Drift Race Won!");
        }
    }
}
