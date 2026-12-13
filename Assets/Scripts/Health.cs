using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public float current;
    public UnityEvent onDeath = new UnityEvent();
    public bool IsDead => current <= 0f;

    void Awake() { current = maxHealth; }

    public void TakeDamage(float amount)
    {
        if (IsDead) return;
        current = Mathf.Max(0f, current - amount);
        if (IsDead) { onDeath?.Invoke(); }
    }

    public void Heal(float amount) { if (!IsDead) current = Mathf.Min(maxHealth, current + amount); }
}
