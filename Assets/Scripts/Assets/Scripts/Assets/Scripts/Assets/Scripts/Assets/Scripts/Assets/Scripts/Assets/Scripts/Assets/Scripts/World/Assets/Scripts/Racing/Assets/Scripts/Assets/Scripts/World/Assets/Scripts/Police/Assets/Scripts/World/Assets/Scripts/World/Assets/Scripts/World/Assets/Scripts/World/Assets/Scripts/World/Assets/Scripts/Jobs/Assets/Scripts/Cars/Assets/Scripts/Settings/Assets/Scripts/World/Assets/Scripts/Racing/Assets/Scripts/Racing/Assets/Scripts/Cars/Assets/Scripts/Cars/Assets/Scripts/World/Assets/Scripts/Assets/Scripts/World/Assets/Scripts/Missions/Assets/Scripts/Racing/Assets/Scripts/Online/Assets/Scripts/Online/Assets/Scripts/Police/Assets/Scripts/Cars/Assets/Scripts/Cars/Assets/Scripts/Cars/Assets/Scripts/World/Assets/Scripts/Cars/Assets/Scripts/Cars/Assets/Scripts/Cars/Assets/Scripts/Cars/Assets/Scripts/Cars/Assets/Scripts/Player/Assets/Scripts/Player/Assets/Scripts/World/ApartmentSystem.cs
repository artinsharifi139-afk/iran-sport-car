
using UnityEngine;

public class ApartmentSystem : MonoBehaviour
{
    public int apartmentPrice = 150000;
    public bool isOwned = false;

    private PlayerEconomy economy;

    void Start()
    {
        economy = FindFirstObjectByType<PlayerEconomy>();
    }

    public void BuyApartment()
    {
        if (isOwned || economy == null)
            return;

        if (economy.SpendMoney(apartmentPrice))
        {
            isOwned = true;
            Debug.Log("Apartment Purchased!");
        }
        else
        {
            Debug.Log("Not Enough Money!");
        }
    }
}
