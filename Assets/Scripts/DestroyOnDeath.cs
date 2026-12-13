using UnityEngine;

[RequireComponent(typeof(Health))]
public class DestroyOnDeath : MonoBehaviour
{
    void Start() { GetComponent<Health>().onDeath.AddListener(() => Destroy(gameObject)); }
}
