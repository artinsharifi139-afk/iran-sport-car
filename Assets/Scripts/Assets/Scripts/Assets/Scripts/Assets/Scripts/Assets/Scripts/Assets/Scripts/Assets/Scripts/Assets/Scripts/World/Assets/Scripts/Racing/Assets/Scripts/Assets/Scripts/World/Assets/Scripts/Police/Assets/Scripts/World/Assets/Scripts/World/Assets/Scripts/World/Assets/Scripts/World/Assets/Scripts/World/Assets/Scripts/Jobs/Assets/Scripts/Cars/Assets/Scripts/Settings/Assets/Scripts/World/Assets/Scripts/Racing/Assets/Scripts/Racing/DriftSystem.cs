
using UnityEngine;

public class DriftSystem : MonoBehaviour
{
    public Rigidbody carBody;
    public float minimumSpeed = 8f;
    public float minimumAngle = 15f;

    public int driftScore = 0;
    public float scoreMultiplier = 10f;

    void Update()
    {
        if (carBody == null) return;

        Vector3 velocity = carBody.linearVelocity;

        if (velocity.magnitude < minimumSpeed)
            return;

        float angle = Vector3.Angle(
            transform.forward,
            velocity
        );

        if (angle >= minimumAngle)
        {
            driftScore += Mathf.RoundToInt(
                Time.deltaTime * scoreMultiplier * angle
            );
        }
    }

    public void ResetScore()
    {
        driftScore = 0;
    }
}
