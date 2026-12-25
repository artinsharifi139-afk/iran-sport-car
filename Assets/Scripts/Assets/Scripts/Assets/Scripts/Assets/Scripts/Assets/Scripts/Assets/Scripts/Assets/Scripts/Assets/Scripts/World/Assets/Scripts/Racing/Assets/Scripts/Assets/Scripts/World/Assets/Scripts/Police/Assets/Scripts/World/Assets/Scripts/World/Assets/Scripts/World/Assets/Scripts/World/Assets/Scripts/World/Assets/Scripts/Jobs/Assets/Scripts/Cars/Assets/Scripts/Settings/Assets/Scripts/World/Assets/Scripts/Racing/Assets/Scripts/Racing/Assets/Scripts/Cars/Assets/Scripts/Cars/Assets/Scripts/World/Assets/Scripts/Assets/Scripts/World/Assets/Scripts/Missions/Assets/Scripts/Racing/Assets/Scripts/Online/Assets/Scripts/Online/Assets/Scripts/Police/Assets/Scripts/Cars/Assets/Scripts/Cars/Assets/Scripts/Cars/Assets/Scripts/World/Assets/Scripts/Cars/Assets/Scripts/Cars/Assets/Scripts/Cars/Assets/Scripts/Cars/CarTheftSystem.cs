
using UnityEngine;

public class CarTheftSystem : MonoBehaviour
{
    public CarLockSystem carLock;
    public GarageSystem garage;
    public GameObject targetCar;

    public bool isStolen = false;

    public void StealCar()
    {
        if (isStolen || carLock == null || garage == null)
            return;

        if (!carLock.CanEnter())
        {
            Debug.Log("Car is Locked!");
            return;
        }

        garage.AddCar(targetCar);
        isStolen = true;

        Debug.Log("Car Stolen!");
    }
}
