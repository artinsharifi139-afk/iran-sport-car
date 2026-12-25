
using UnityEngine;
using Unity.Netcode;

public class OnlineChat : NetworkBehaviour
{
    public void SendMessageToPlayers(string message)
    {
        if (!IsClient || string.IsNullOrWhiteSpace(message))
            return;

        SendMessageServerRpc(message);
    }

    [ServerRpc(RequireOwnership = false)]
    void SendMessageServerRpc(string message)
    {
        ReceiveMessageClientRpc(message);
    }

    [ClientRpc]
    void ReceiveMessageClientRpc(string message)
    {
        Debug.Log("Player: " + message);
    }
}
