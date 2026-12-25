
using UnityEngine;

public class BankSystem : MonoBehaviour
{
    public int bankBalance = 0;

    private PlayerEconomy economy;

    void Start()
    {
        economy = FindFirstObjectByType<PlayerEconomy>();
    }

    public void Deposit(int amount)
    {
        if (economy == null || amount <= 0)
            return;

        if (economy.SpendMoney(amount))
        {
            bankBalance += amount;
            Debug.Log("Money Deposited: " + amount);
        }
    }

    public void Withdraw(int amount)
    {
        if (economy == null || amount <= 0)
            return;

        if (bankBalance >= amount)
        {
            bankBalance -= amount;
            economy.EarnMoney(amount);
            Debug.Log("Money Withdrawn: " + amount);
        }
    }
}
