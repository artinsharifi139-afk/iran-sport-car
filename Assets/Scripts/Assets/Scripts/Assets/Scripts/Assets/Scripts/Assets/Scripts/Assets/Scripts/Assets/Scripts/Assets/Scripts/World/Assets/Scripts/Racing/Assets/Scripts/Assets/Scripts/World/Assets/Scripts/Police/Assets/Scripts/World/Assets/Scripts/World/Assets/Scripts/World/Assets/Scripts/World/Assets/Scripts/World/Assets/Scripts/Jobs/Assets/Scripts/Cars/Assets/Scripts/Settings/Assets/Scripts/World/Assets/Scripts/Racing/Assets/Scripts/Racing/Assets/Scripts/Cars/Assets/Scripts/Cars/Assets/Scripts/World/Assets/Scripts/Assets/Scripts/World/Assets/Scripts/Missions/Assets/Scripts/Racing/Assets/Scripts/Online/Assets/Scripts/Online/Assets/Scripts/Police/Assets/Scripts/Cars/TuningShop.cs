
using UnityEngine;

public class TuningShop : MonoBehaviour
{
    public int engineCost = 5000;
    public int brakeCost = 3000;

    public float enginePower = 1f;
    public float brakePower = 1f;

    private PlayerEconomy economy;

    void Start()
    {
        economy = FindFirstObjectByType<PlayerEconomy>();
    }

    public void UpgradeEngine()
    {
        if (economy == null) return;

        if (economy.SpendMoney(engineCost))
        {
            enginePower += 0.2f;
            Debug.Log("Engine Upgraded!");
        }
    }

    public void UpgradeBrakes()
    {
        if (economy == null) return;

        if (economy.SpendMoney(brakeCost))
        {
            brakePower += 0.2f;
            Debug.Log("Brakes Upgraded!");
        }
    }
}
