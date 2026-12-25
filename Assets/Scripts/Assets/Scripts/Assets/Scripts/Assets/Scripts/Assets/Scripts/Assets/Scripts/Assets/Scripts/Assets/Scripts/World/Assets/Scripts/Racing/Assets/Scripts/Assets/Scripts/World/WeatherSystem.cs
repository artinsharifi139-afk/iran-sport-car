
using UnityEngine;

public class WeatherSystem : MonoBehaviour
{
    public Light sun;
    public ParticleSystem rain;
    public ParticleSystem snow;

    public float dayLength = 600f;
    private float timeOfDay = 12f;

    public enum Weather
    {
        Sunny,
        Rainy,
        Snowy
    }

    public Weather currentWeather = Weather.Sunny;

    void Update()
    {
        timeOfDay += Time.deltaTime * 24f / dayLength;

        if (timeOfDay >= 24f)
            timeOfDay = 0f;

        if (sun != null)
        {
            sun.transform.rotation =
                Quaternion.Euler((timeOfDay / 24f) * 360f - 90f, 170f, 0f);

            sun.intensity = timeOfDay > 6f && timeOfDay < 18f
                ? 1f : 0.1f;
        }
    }

    public void SetWeather(Weather weather)
    {
        currentWeather = weather;

        if (rain != null)
        {
            if (weather == Weather.Rainy)
                rain.Play();
            else
                rain.Stop();
        }

        if (snow != null)
        {
            if (weather == Weather.Snowy)
                snow.Play();
            else
                snow.Stop();
        }
    }
}
