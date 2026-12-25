
using UnityEngine;

public class MissionSystem : MonoBehaviour
{
    public string missionName;
    public int reward = 5000;

    private bool missionActive;
    private bool missionCompleted;

    private PlayerEconomy economy;

    void Start()
    {
        economy = FindFirstObjectByType<PlayerEconomy>();
    }

    public void StartMission()
    {
        if (missionCompleted) return;

        missionActive = true;
        Debug.Log("Mission Started: " + missionName);
    }

    public void CompleteMission()
    {
        if (!missionActive || missionCompleted)
            return;

        missionActive = false;
        missionCompleted = true;

        if (economy != null)
            economy.EarnMoney(reward);

        Debug.Log("Mission Completed!");
    }

    public void ResetMission()
    {
        missionActive = false;
        missionCompleted = false;
    }
}
