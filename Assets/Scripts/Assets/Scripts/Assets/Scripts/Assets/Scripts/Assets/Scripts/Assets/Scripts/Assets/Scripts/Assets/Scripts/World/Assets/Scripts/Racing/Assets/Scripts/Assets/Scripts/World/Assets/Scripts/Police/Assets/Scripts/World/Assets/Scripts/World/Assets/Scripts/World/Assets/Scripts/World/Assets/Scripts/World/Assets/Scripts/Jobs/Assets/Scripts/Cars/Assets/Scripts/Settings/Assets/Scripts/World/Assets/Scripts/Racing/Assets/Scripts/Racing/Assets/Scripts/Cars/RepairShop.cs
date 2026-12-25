
using UnityEngine;

public class RepairShop : MonoBehaviour
{
    public int repairCost = 2000;
    public CarDamage carDamage;

    private PlayerEconomy economy;

    void Start()
    {
        economy = FindFirstObjectByType<PlayerEconomy>();
    }

    public void RepairCar()
    {
        if (carDamage == null || economy == null)
            return;

        if (economy.SpendMoney(repairCost))
        {
            carDamage.Repair();
            Debug.Log("Car Repaired!");
        }
        else
        {
            Debug.Log("Not Enough Money!");
        }
    }
}
