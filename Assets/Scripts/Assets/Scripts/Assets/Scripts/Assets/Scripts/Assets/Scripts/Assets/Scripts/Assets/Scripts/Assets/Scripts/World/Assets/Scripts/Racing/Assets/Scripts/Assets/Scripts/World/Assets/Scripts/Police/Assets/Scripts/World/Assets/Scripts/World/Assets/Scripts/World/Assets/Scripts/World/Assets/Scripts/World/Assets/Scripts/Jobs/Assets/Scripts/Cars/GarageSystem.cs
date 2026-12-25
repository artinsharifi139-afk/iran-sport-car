
using UnityEngine;
using System.Collections.Generic;

public class GarageSystem : MonoBehaviour
{
    public List<GameObject> ownedCars =
        new List<GameObject>();

    public Transform spawnPoint;

    private GameObject activeCar;

    public void AddCar(GameObject car)
    {
        if (car == null || ownedCars.Contains(car))
            return;

        ownedCars.Add(car);
        Debug.Log("Car added to garage!");
    }

    public void SelectCar(int index)
    {
        if (index < 0 || index >= ownedCars.Count)
            return;

        if (activeCar != null)
            activeCar.SetActive(false);

        activeCar = ownedCars[index];

        if (activeCar != null)
        {
            activeCar.transform.position = spawnPoint.position;
            activeCar.transform.rotation = spawnPoint.rotation;
            activeCar.SetActive(true);
        }
    }

    public int GetCarCount()
    {
        return ownedCars.Count;
    }
}
