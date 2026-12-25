
using UnityEngine;

public class DayNightSystem : MonoBehaviour
{
    public Light sun;
    public float dayLength = 600f;

    private float timer = 0f;

    void Update()
    {
        if (sun == null) return;

        timer += Time.deltaTime;

        float time = (timer % dayLength) / dayLength;

        float angle = time * 360f - 90f;

        sun.transform.rotation =
            Quaternion.Euler(angle, 170f, 0f);

        float intensity =
            Mathf.Clamp01(Mathf.Sin(time * Mathf.PI * 2f));

        sun.intensity = intensity;
    }
}
