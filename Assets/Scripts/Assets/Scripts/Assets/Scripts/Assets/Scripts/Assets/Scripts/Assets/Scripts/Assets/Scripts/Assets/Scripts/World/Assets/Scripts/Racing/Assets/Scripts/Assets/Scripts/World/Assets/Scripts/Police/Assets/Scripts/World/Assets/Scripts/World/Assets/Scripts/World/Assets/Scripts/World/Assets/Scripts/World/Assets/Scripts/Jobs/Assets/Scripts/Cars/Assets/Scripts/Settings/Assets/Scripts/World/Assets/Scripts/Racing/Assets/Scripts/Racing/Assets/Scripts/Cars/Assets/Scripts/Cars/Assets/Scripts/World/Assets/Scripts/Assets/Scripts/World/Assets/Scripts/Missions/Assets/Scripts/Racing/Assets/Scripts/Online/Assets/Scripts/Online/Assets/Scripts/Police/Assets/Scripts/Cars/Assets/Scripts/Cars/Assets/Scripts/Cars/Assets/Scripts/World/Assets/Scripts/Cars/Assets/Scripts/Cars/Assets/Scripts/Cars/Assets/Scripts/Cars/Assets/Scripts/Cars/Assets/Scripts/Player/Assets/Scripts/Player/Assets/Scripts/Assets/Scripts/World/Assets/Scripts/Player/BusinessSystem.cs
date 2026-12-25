
using UnityEngine;

public class BusinessSystem : MonoBehaviour
{
    public int businessPrice = 200000;
    public bool isOwned = false;

    private PlayerEconomy economy;

    void Start()
    {
        economy = FindFirstObjectByType<PlayerEconomy>();
    }

    public void BuyBusiness()
    {
        if (isOwned || economy == null)
            return;

        if (economy.SpendMoney(businessPrice))
        {
            isOwned = true;
            Debug.Log("Business Purchased!");
        }
        else
        {
            Debug.Log("Not Enough Money!");
        }
    }
}
