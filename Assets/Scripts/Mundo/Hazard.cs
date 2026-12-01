using UnityEngine;

// ELEGIA - perigo do cenário (espinhos da Corrupção). Precisa de um Collider2D com "Is Trigger".
public class Hazard : MonoBehaviour
{
    public int damage = 1;

    void OnTriggerStay2D(Collider2D other)
    {
        var vida = other.GetComponentInParent<PlayerHealth>();
        if (vida != null) vida.TakeDamage(damage, transform.position);
    }
}
