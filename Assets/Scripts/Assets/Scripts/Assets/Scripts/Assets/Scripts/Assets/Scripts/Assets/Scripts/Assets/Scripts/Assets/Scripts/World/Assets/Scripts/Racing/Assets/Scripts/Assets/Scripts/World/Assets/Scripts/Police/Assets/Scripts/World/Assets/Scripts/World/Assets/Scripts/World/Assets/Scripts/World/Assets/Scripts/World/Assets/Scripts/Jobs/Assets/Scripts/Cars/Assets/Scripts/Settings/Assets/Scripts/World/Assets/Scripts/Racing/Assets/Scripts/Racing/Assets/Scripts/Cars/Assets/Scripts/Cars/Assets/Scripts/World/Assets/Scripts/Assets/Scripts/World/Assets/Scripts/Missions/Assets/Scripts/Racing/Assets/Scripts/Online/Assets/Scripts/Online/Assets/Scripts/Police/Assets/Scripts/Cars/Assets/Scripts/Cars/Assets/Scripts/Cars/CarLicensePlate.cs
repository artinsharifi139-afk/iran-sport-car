
using UnityEngine;
using UnityEngine.UI;

public class CarLicensePlate : MonoBehaviour
{
    public Text plateText;

    public void SetPlate(string cityCode, string number)
    {
        if (plateText == null) return;

        plateText.text = number + " | " + cityCode;
    }

    public void GeneratePlate()
    {
        string number = Random.Range(10000, 99999).ToString();
        string city = Random.Range(11, 99).ToString();

        SetPlate(city, number);
    }
}
