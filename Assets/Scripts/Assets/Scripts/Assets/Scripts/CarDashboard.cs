
using UnityEngine;
using UnityEngine.UI;

public class CarDashboard : MonoBehaviour
{
    public Rigidbody car;
    public Text speedText;
    public Text gearText;

    void Update()
    {
        if (car == null) return;

        float speed = car.linearVelocity.magnitude * 3.6f;

        if (speedText != null)
            speedText.text = Mathf.RoundToInt(speed) + " KM/H";

        if (gearText != null)
        {
            string gear = speed < 1 ? "N" :
                          speed < 20 ? "1" :
                          speed < 40 ? "2" :
                          speed < 70 ? "3" :
                          speed < 110 ? "4" : "5";

            gearText.text = gear;
        }
    }
}
