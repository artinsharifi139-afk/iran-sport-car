
using UnityEngine;

public class PoliceChase : MonoBehaviour
{
    public Transform player;
    public float speed = 12f;
    public float rotationSpeed = 5f;
    public float chaseDistance = 60f;
    public float stopDistance = 5f;

    private bool chasing = false;

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        chasing = distance <= chaseDistance;

        if (!chasing) return;

        Vector3 direction =
            player.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude > 0.1f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        if (distance > stopDistance)
        {
            transform.position +=
                transform.forward * speed * Time.deltaTime;
        }
    }

    public void StartChase()
    {
        chasing = true;
    }

    public void StopChase()
    {
        chasing = false;
    }
}
