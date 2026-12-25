
using UnityEngine;

public class CarFuel : MonoBehaviour
{
    public float maxFuel = 60f;
    public float currentFuel = 60f;
    public float fuelConsumption = 0.02f;

    public bool IsEmpty => currentFuel <= 0f;

    void Update()
    {
        if (IsEmpty) return;

        if (Mathf.Abs(Input.GetAxis("Vertical")) > 0.1f)
        {
            currentFuel -= fuelConsumption * Time.deltaTime;
            currentFuel = Mathf.Max(0, currentFuel);
        }
    }

    public void Refuel(float amount)
    {
        currentFuel = Mathf.Clamp(
            currentFuel + amount, 0, maxFuel
        );
    }
}
