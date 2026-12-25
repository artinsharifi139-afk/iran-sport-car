
using UnityEngine;
using Unity.Netcode;

public class OnlineRaceManager : NetworkBehaviour
{
    public NetworkVariable<int> raceState =
        new NetworkVariable<int>(0);

    public void StartOnlineRace()
    {
        if (!IsServer) return;

        raceState.Value = 1;
    }

    public void FinishOnlineRace()
    {
        if (!IsServer) return;

        raceState.Value = 2;
    }
}
