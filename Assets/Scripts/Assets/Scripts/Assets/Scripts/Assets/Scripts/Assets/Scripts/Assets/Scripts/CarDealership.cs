
using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class CarOffer
{
    public string carName;
    public int price;
    public GameObject carPrefab;
}

public class CarDealership : MonoBehaviour
{
    public int playerMoney = 50000000;
    public List<CarOffer> cars = new List<CarOffer>();

    public GameObject BuyCar(int index)
    {
        if (index < 0 || index >= cars.Count)
            return null;

        CarOffer offer = cars[index];

        if (playerMoney < offer.price)
        {
            Debug.Log("Not enough money!");
            return null;
        }

        if (offer.carPrefab == null)
            return null;

        playerMoney -= offer.price;

        GameObject newCar = Instantiate(
            offer.carPrefab,
            transform.position,
            transform.rotation
        );

        Debug.Log("Purchased: " + offer.carName);

        return newCar;
    }
}
