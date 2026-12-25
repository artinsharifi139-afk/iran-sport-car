
using UnityEngine;

public class HouseSystem : MonoBehaviour
{
    public int housePrice = 50000;
    public int sellPrice = 35000;

    public bool isOwned = false;

    public void BuyHouse()
    {
        if (isOwned)
        {
            Debug.Log("You already own this house!");
            return;
        }

        PlayerEconomy economy =
            FindFirstObjectByType<PlayerEconomy>();

        if (economy == null) return;

        if (economy.SpendMoney(housePrice))
        {
            isOwned = true;
            Debug.Log("House Purchased!");
        }
    }

    public void SellHouse()
    {
        if (!isOwned) return;

        PlayerEconomy economy =
            FindFirstObjectByType<PlayerEconomy>();

        if (economy == null) return;

        economy.EarnMoney(sellPrice);
        isOwned = false;

        Debug.Log("House Sold!");
    }
}
