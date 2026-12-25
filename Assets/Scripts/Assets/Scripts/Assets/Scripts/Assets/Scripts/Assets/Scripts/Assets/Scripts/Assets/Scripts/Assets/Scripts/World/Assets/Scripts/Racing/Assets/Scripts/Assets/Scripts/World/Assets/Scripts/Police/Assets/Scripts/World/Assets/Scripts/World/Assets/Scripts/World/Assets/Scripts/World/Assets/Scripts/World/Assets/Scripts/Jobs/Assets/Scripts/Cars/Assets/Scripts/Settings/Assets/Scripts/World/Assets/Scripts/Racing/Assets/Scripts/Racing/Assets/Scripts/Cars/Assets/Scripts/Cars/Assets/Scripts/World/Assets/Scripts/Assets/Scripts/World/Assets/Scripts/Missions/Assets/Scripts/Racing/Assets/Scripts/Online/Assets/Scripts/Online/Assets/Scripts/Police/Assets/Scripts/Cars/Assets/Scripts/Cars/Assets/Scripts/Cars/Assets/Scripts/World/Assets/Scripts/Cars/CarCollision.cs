
using UnityEngine;

public class CarCollision : MonoBehaviour
{
    public CarDamage damage;
    public float damageMultiplier = 2f;
    public float minimumImpact = 5f;

    private void OnCollisionEnter(Collision collision)
    {
        if (damage == null) return;

        float impact = collision.relativeVelocity.magnitude;

        if (impact >= minimumImpact)
        {
            float damageAmount =
                (impact - minimumImpact) * damageMultiplier;

            damage.TakeDamage(damageAmount);

            Debug.Log("Car Crash! Damage: " + damageAmount);
        }
    }
}
