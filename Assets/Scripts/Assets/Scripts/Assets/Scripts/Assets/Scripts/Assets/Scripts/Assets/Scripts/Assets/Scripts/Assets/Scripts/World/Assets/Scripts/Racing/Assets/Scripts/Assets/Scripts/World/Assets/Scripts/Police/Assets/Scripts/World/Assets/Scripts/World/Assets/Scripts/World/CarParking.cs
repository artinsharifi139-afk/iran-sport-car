
using UnityEngine;

public class CarParking : MonoBehaviour
{
    public Transform parkingPosition;
    public GameObject playerCar;

    private bool parked = false;

    public void ParkCar()
    {
        if (playerCar == null || parkingPosition == null)
            return;

        playerCar.transform.position =
            parkingPosition.position;

        playerCar.transform.rotation =
            parkingPosition.rotation;

        Rigidbody rb = playerCar.GetComponent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }

        parked = true;
        Debug.Log("Car Parked!");
    }

    public void UnparkCar()
    {
        if (!parked) return;

        Rigidbody rb = playerCar.GetComponent<Rigidbody>();

        if (rb != null)
            rb.isKinematic = false;

        parked = false;
        Debug.Log("Car Unparked!");
    }
}
