
using UnityEngine;

public class SmartPoliceAI : MonoBehaviour
{
    public Transform player;
    public float speed = 14f;
    public float detectionRange = 80f;
    public float turnSpeed = 5f;

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        if (distance > detectionRange) return;

        Vector3 direction =
            player.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.1f) return;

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
