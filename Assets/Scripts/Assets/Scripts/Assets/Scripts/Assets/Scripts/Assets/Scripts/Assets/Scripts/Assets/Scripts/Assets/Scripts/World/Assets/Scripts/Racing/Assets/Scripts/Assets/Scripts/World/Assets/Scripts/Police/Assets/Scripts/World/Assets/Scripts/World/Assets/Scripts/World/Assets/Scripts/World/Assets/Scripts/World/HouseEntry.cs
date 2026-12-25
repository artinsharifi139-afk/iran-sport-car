
using UnityEngine;

public class HouseEntry : MonoBehaviour
{
    public Transform player;
    public Transform insidePosition;
    public Transform outsidePosition;

    private bool isInside = false;

    public void EnterHouse()
    {
        if (player == null || insidePosition == null)
            return;

        player.position = insidePosition.position;
        player.rotation = insidePosition.rotation;

        isInside = true;
        Debug.Log("Entered House");
    }

    public void ExitHouse()
    {
        if (!isInside || player == null || outsidePosition == null)
            return;

        player.position = outsidePosition.position;
        player.rotation = outsidePosition.rotation;

        isInside = false;
        Debug.Log("Exited House");
    }
}
