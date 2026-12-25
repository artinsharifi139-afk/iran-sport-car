
using UnityEngine;

public class HouseRentalSystem : MonoBehaviour
{
    public int rentPrice = 3000;
    public bool isRented = false;

    private PlayerEconomy economy;

    void Start()
    {
        economy = FindFirstObjectByType<PlayerEconomy>();
    }

    public void RentHouse()
    {
        if (isRented || economy == null)
            return;

        if (economy.SpendMoney(rentPrice))
        {
            isRented = true;
            Debug.Log("House Rented!");
        }
        else
        {
            Debug.Log("Not Enough Money!");
        }
    }

    public void EndRental()
    {
        isRented = false;
        Debug.Log("Rental Ended!");
    }
}
