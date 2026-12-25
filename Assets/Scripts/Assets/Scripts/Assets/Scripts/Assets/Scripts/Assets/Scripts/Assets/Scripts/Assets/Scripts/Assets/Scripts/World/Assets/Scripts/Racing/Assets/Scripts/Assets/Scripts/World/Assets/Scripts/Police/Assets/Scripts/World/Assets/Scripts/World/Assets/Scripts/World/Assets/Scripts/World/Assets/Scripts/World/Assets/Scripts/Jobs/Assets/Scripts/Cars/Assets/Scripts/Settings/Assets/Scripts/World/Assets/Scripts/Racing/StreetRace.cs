
using UnityEngine;

public class StreetRace : MonoBehaviour
{
    public int prizeMoney = 10000;
    public float raceTime;
    public bool raceStarted = false;

    private PlayerEconomy economy;

    void Start()
    {
        economy = FindFirstObjectByType<PlayerEconomy>();
    }

    void Update()
    {
        if (raceStarted)
            raceTime += Time.deltaTime;
    }

    public void StartRace()
    {
        raceTime = 0f;
        raceStarted = true;

        Debug.Log("Race Started!");
    }

    public void FinishRace()
    {
        if (!raceStarted) return;

        raceStarted = false;

        if (economy != null)
            economy.EarnMoney(prizeMoney);

        Debug.Log("Race Finished! Time: " + raceTime);
    }
}
