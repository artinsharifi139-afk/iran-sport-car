
using UnityEngine;

public class JobSystem : MonoBehaviour
{
    public int taxiReward = 1500;
    public int deliveryReward = 2000;
    public int truckReward = 5000;

    private PlayerEconomy economy;

    void Start()
    {
        economy = FindFirstObjectByType<PlayerEconomy>();
    }

    public void CompleteTaxiJob()
    {
        GiveReward(taxiReward, "Taxi");
    }

    public void CompleteDeliveryJob()
    {
        GiveReward(deliveryReward, "Delivery");
    }

    public void CompleteTruckJob()
    {
        GiveReward(truckReward, "Truck");
    }

    void GiveReward(int amount, string jobName)
    {
        if (economy == null) return;

        economy.EarnMoney(amount);

        Debug.Log(jobName + " completed! Reward: " + amount);
    }
}
