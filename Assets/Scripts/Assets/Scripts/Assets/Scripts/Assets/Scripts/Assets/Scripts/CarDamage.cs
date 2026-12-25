
using UnityEngine;

public class CarDamage : MonoBehaviour
{
    [Range(0, 100)]
    public float health = 100f;

    public float repairCost = 500f;

    public bool IsDamaged => health < 100f;

    void OnCollisionEnter(Collision collision)
    {
        float impact = collision.relativeVelocity.magnitude;

        if (impact > 3f)
        {
            float damage = (impact - 3f) * 2f;
            health = Mathf.Max(0, health - damage);

            Debug.Log("Car Damage: " + damage);
        }
    }

    public void Repair()
    {
        health = 100f;
        Debug.Log("Car Repaired!");
    }
}
