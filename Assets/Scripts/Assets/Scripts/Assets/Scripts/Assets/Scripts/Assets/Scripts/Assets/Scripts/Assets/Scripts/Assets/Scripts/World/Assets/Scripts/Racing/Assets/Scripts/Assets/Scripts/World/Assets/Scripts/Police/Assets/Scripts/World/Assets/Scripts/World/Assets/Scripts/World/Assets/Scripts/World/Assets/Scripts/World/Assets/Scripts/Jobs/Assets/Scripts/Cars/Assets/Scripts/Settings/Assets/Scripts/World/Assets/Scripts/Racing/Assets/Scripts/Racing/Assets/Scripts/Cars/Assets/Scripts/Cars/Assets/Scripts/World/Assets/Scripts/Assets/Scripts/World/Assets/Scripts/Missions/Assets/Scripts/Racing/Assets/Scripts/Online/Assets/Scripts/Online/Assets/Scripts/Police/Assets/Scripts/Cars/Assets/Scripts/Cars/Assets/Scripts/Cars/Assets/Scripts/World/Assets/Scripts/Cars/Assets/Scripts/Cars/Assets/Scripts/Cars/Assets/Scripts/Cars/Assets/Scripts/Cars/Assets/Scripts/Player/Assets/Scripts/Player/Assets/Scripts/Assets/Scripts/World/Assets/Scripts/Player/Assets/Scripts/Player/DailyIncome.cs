
using UnityEngine;

public class DailyIncome : MonoBehaviour
{
    public int dailyReward = 5000;

    private PlayerEconomy economy;
    private int lastPaidDay = -1;

    void Start()
    {
        economy = FindFirstObjectByType<PlayerEconomy>();
    }

    public void CollectDailyIncome(int gameDay)
    {
        if (economy == null || gameDay <= lastPaidDay)
            return;

        economy.EarnMoney(dailyReward);
        lastPaidDay = gameDay;

        Debug.Log("Daily Income: " + dailyReward);
    }
}
