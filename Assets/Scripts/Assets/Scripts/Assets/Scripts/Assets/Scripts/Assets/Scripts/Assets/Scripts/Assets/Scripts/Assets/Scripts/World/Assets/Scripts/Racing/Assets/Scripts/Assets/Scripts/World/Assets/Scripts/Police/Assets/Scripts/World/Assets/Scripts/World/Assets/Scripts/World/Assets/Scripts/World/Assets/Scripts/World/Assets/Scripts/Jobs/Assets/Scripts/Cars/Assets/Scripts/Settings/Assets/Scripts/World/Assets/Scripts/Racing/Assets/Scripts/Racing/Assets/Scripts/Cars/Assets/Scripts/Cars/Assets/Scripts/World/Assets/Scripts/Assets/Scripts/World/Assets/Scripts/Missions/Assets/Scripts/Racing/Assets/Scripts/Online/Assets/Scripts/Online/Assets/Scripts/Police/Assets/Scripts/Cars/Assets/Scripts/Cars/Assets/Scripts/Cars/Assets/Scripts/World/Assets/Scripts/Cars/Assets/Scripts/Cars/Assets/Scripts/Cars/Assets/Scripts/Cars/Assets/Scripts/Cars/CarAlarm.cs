
using UnityEngine;

public class CarAlarm : MonoBehaviour
{
    public AudioSource alarmSound;
    public CarLockSystem carLock;

    public void TriggerAlarm()
    {
        if (carLock != null && carLock.isLocked)
        {
            if (alarmSound != null && !alarmSound.isPlaying)
                alarmSound.Play();

            Debug.Log("CAR ALARM ACTIVATED!");
        }
    }

    public void StopAlarm()
    {
        if (alarmSound != null)
            alarmSound.Stop();
    }
}
