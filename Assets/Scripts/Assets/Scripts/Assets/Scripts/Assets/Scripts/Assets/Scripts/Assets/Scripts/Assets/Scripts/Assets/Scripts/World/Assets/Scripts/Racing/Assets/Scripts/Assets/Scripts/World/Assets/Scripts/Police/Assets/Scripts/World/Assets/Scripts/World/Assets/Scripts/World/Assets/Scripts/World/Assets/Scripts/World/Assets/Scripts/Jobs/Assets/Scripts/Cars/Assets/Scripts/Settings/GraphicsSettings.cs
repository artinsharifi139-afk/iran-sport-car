
using UnityEngine;

public class GraphicsSettings : MonoBehaviour
{
    public void SetLow()
    {
        QualitySettings.SetQualityLevel(0);
        Application.targetFrameRate = 30;
        Debug.Log("Graphics: Low");
    }

    public void SetMedium()
    {
        QualitySettings.SetQualityLevel(2);
        Application.targetFrameRate = 45;
        Debug.Log("Graphics: Medium");
    }

    public void SetHigh()
    {
        QualitySettings.SetQualityLevel(4);
        Application.targetFrameRate = 60;
        Debug.Log("Graphics: High");
    }

    public void SetUltra()
    {
        QualitySettings.SetQualityLevel(
            QualitySettings.names.Length - 1
        );

        Application.targetFrameRate = 60;
        Debug.Log("Graphics: Ultra");
    }
}
