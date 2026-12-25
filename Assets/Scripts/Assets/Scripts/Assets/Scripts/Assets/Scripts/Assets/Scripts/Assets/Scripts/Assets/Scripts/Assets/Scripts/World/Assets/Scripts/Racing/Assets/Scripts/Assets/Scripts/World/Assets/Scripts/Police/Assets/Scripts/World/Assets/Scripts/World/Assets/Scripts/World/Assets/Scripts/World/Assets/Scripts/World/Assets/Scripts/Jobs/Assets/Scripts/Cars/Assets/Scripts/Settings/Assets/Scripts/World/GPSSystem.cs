
using UnityEngine;
using UnityEngine.UI;

public class GPSSystem : MonoBehaviour
{
    public Transform player;
    public Transform destination;

    public Text distanceText;
    public RectTransform compassArrow;

    void Update()
    {
        if (player == null || destination == null)
            return;

        Vector3 direction =
            destination.position - player.position;

        float distance = direction.magnitude;

        if (distanceText != null)
        {
            distanceText.text =
                "Distance: " + Mathf.Round(distance) + " m";
        }

        if (compassArrow != null)
        {
            Vector3 localDirection =
                player.InverseTransformDirection(direction);

            float angle = Mathf.Atan2(
                localDirection.x,
                localDirection.z
            ) * Mathf.Rad2Deg;

            compassArrow.localRotation =
                Quaternion.Euler(0, 0, -angle);
        }
    }

    public void SetDestination(Transform newDestination)
    {
        destination = newDestination;
    }
}
