
using UnityEngine;

public class CarLockSystem : MonoBehaviour
{
    public bool isLocked = true;

    public void LockCar()
    {
        isLocked = true;
        Debug.Log("Car Locked!");
    }

    public void UnlockCar()
    {
        isLocked = false;
        Debug.Log("Car Unlocked!");
    }

    public bool CanEnter()
    {
        return !isLocked;
    }
}
