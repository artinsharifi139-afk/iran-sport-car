
using UnityEngine;

public class GasStation : MonoBehaviour
{
    public CarFuel carFuel;
    public int fuelPrice = 100;
    public int fuelAmount = 20;

    private PlayerEconomy economy;

    void Start()
    {
        economy = FindFirstObjectByType<PlayerEconomy>();
    }

    public void Refuel()
    {
        if (economy == null || carFuel == null)
            return;

        if (economy.SpendMoney(fuelPrice))
        {
            carFuel.Refuel(fuelAmount);
            Debug.Log("Fuel Added!");
        }
        else
        {
            Debug.Log("Not Enough Money!");
        }
    }
}
