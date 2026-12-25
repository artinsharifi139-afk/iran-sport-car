
using UnityEngine;

public class CityTraffic : MonoBehaviour
{
    public Transform[] waypoints;
    public float speed = 10f;
    public float turnSpeed = 4f;

    private int currentPoint = 0;

    void Update()
    {
        if (waypoints == null || waypoints.Length == 0)
            return;

        Transform target = waypoints[currentPoint];

        Vector3 direction = target.position - transform.position;
        direction.y = 0f;

        if (direction.magnitude < 2f)
        {
            currentPoint = (currentPoint + 1) % waypoints.Length;
            return;
        }

        Quaternion rotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            rotation,
            turnSpeed * Time.deltaTime
        );

        transform.position +=
            transform.forward * speed * Time.deltaTime;
    }
}
