
using UnityEngine;

public class WeatherSystem : MonoBehaviour
{
    public ParticleSystem rain;
    public ParticleSystem snow;

    public void SetSunny()
    {
        StopWeather();
        Debug.Log("Sunny Weather");
    }

    public void SetRainy()
    {
        StopWeather();

        if (rain != null)
            rain.Play();

        Debug.Log("Rainy Weather");
    }

    public void SetSnowy()
    {
        StopWeather();

        if (snow != null)
            snow.Play();

        Debug.Log("Snowy Weather");
    }

    void StopWeather()
    {
        if (rain != null) rain.Stop();

        if (snow != null) snow.Stop();
    }
}
