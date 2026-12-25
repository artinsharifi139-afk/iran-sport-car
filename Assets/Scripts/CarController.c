
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Car Settings")]
    public float acceleration = 9000f;
    public float maxSpeed = 45f;
    public float brakeForce = 12000f;
    public float steeringPower = 100f;

    [Header("Wheel Colliders")]
    public WheelCollider frontLeft;
    public WheelCollider frontRight;
    public WheelCollider rearLeft;
    public WheelCollider rearRight;

    private Rigidbody rb;
    private float throttle;
    private float steering;
    private bool braking;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.mass = 1400f;
        rb.centerOfMass = new Vector3(0, -0.5f, 0);
    }

    void Update()
    {
        throttle = Input.GetAxis("Vertical");
        steering = Input.GetAxis("Horizontal");
        braking = Input.GetKey(KeyCode.Space);
    }

    void FixedUpdate()
    {
        float speed = rb.linearVelocity.magnitude * 3.6f;

        if (speed < maxSpeed || throttle < 0)
        {
            float motor = throttle * acceleration;
            rearLeft.motorTorque = motor;
            rearRight.motorTorque = motor;
        }
        else
        {
            rearLeft.motorTorque = 0;
            rearRight.motorTorque = 0;
        }

        frontLeft.steerAngle = steering * steeringPower;
        frontRight.steerAngle = steering * steeringPower;

        float brake = braking ? brakeForce : 0f;

        frontLeft.brakeTorque = brake;
        frontRight.brakeTorque = brake;
        rearLeft.brakeTorque = brake;
        rearRight.brakeTorque = brake;
    }
}
