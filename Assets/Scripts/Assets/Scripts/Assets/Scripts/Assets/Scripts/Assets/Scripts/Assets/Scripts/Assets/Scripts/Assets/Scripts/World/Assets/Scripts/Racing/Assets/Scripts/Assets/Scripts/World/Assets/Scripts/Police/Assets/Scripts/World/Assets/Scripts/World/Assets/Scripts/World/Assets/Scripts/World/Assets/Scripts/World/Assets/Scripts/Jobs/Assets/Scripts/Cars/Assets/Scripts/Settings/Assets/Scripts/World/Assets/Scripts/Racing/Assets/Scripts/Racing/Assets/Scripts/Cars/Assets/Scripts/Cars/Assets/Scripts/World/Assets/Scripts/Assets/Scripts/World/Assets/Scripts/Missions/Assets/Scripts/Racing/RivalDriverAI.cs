
using UnityEngine;

public class RivalDriverAI : MonoBehaviour
{
    public Transform[] checkpoints;
    public float speed = 15f;
    public float turnSpeed = 4f;

    private int currentCheckpoint;

    void Update()
    {
        if (checkpoints == null ||
            checkpoints.Length == 0)
            return;

        Transform target =
            checkpoints[currentCheckpoint];

        Vector3 direction =
            target.position - transform.position;

        direction.y = 0f;

        if (direction.magnitude < 3f)
        {
            currentCheckpoint =
                (currentCheckpoint + 1) %
                checkpoints.Length;

            return;
        }

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            turnSpeed * Time.deltaTime
        );

        transform.position +=
            transform.forward * speed * Time.deltaTime;
    }
}
