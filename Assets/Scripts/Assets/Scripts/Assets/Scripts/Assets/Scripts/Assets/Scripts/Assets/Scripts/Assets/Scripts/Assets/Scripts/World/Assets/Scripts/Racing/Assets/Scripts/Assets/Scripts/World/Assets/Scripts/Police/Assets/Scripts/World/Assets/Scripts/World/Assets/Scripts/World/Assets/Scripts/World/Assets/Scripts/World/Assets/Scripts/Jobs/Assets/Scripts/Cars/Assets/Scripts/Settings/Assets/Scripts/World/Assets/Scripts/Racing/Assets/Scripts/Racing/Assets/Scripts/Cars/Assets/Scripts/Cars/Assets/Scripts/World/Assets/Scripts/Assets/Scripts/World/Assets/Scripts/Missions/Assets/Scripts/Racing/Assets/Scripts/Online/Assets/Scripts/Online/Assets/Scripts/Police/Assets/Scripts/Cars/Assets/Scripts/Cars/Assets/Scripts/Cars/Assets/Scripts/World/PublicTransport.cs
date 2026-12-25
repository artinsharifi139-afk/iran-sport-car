
using UnityEngine;

public class PublicTransport : MonoBehaviour
{
    public Transform[] busStops;
    public float speed = 10f;

    private int currentStop = 0;

    void Update()
    {
        if (busStops == null || busStops.Length == 0)
            return;

        Transform target = busStops[currentStop];

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            speed * Time.deltaTime
        );

        Vector3 direction = target.position - transform.position;

        if (direction.sqrMagnitude > 0.1f)
        {
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(direction),
                3f * Time.deltaTime
            );
        }

        if (Vector3.Distance(transform.position, target.position) < 2f)
        {
            currentStop = (currentStop + 1) % busStops.Length;
        }
    }
}
