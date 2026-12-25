
using UnityEngine;

public class PlayerEconomy : MonoBehaviour
{
    public long money = 50000000;

    public bool SpendMoney(long amount)
    {
        if (amount <= 0 || money < amount)
            return false;

        money -= amount;
        return true;
    }

    public void EarnMoney(long amount)
    {
        if (amount > 0)
            money += amount;
    }

    public void CompleteJob()
    {
        EarnMoney(250000);
        Debug.Log("Job completed! Reward: 250000");
    }

    public void CompleteRace()
    {
        EarnMoney(500000);
        Debug.Log("Race completed! Reward: 500000");
    }
}
