
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class CarItem
{
    public string carName;
    public int price;
    public GameObject carPrefab;
}

public class CarShop : MonoBehaviour
{
    public List<CarItem> cars = new List<CarItem>();
    public Transform spawnPoint;

    private PlayerEconomy economy;

    void Start()
    {
        economy = FindFirstObjectByType<PlayerEconomy>();
    }

    public void BuyCar(int index)
    {
        if (economy == null ||
            index < 0 ||
            index >= cars.Count)
            return;

        CarItem car = cars[index];

        if (car.carPrefab == null) return;

        if (economy.SpendMoney(car.price))
        {
            Instantiate(
                car.carPrefab,
                spawnPoint.position,
                spawnPoint.rotation
            );

            Debug.Log(car.carName + " Purchased!");
        }
    }
}
