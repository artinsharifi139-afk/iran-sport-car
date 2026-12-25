
using UnityEngine;

public class CarEnterExit : MonoBehaviour
{
    public Transform player;
    public Transform driverSeat;
    public Transform exitPoint;

    public CarLockSystem carLock;
    public GameObject playerObject;
    public GameObject carCamera;

    private bool insideCar = false;

    public void EnterCar()
    {
        if (insideCar || player == null || driverSeat == null)
            return;

        if (carLock != null && !carLock.CanEnter())
            return;

        player.SetParent(driverSeat);
        player.localPosition = Vector3.zero;
        player.localRotation = Quaternion.identity;

        if (playerObject != null)
            playerObject.SetActive(false);

        if (carCamera != null)
            carCamera.SetActive(true);

        insideCar = true;
    }

    public void ExitCar()
    {
        if (!insideCar || exitPoint == null)
            return;

        player.SetParent(null);
        player.position = exitPoint.position;
        player.rotation = exitPoint.rotation;

        if (playerObject != null)
            playerObject.SetActive(true);

        insideCar = false;
    }
}
