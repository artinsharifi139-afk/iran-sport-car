
using UnityEngine;

public class CityZone : MonoBehaviour
{
    public string zoneName;
    public string zoneDescription;
    public int zoneLevel = 1;

    private bool playerInside;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
            Debug.Log("Welcome to " + zoneName);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
            Debug.Log("Leaving " + zoneName);
        }
    }

    public bool IsPlayerInside()
    {
        return playerInside;
    }
}
