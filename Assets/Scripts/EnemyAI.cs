using UnityEngine;

[RequireComponent(typeof(CharacterController), typeof(Health))]
public class EnemyAI : MonoBehaviour
{
    public Transform target;
    public BattleManager battle;
    public float moveSpeed = 2.2f;
    public float attackRange = 24f;
    public float attackInterval = 1.25f;
    public float damage = 8f;

    CharacterController controller;
    Health targetHealth;
    float nextAttack;
    float verticalSpeed;

    void Awake() { controller = GetComponent<CharacterController>(); }
    void Start() { if (target) targetHealth = target.GetComponent<Health>(); }

    void Update()
    {
        if (!target || !targetHealth || targetHealth.IsDead || (battle && battle.IsOver)) return;

        Vector3 offset = target.position - transform.position;
        offset.y = 0f;
        float distance = offset.magnitude;
        if (distance < 0.01f) return;

        Vector3 direction = offset / distance;
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(direction), 6f * Time.deltaTime);

        Vector3 movement = Vector3.zero;
        if (distance > attackRange * 0.7f) movement = direction * moveSpeed;

        if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
        verticalSpeed += Physics.gravity.y * Time.deltaTime;
        movement.y = verticalSpeed;
        controller.Move(movement * Time.deltaTime);

        if (distance <= attackRange && Time.time >= nextAttack && HasClearShot())
        {
            nextAttack = Time.time + attackInterval;
            targetHealth.TakeDamage(damage);
        }
    }

    // FIX: shoot from body centre toward the player's centre (old version aimed over the player's head)
    bool HasClearShot()
    {
        Vector3 origin = transform.position;
        Vector3 toTarget = target.position - origin;
        if (!Physics.Raycast(origin, toTarget.normalized, out RaycastHit hit, toTarget.magnitude + 1f)) return false;
        return hit.collider.GetComponentInParent<Health>() == targetHealth;
    }
}
