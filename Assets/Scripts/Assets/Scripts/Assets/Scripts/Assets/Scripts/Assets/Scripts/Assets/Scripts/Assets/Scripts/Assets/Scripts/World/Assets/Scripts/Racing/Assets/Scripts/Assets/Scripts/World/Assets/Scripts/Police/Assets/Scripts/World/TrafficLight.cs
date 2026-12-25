
using UnityEngine;

public class TrafficLight : MonoBehaviour
{
    public Light redLight;
    public Light yellowLight;
    public Light greenLight;

    public float redDuration = 10f;
    public float greenDuration = 8f;
    public float yellowDuration = 3f;

    private int state = 0;
    private float timer = 0f;

    void Start()
    {
        SetLights();
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (state == 0 && timer >= redDuration)
            ChangeState(1);

        else if (state == 1 && timer >= greenDuration)
            ChangeState(2);

        else if (state == 2 && timer >= yellowDuration)
            ChangeState(0);
    }

    void ChangeState(int newState)
    {
        state = newState;
        timer = 0f;
        SetLights();
    }

    void SetLights()
    {
        redLight.enabled = state == 0;
        greenLight.enabled = state == 1;
        yellowLight.enabled = state == 2;
    }
}
