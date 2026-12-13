using UnityEngine;

// Hook Fire() to a UI Button (OnClick) and Reload() to another.
public class Weapon : MonoBehaviour
{
    public Camera cam;
    public float damage = 25f;
    public float range = 150f;
    public float fireRate = 0.15f;
    public int magSize = 30;
    public int ammo = 30;
    public int reserve = 120;

    float next;

    public void Fire()
    {
        if (Time.timeScale == 0f || Time.time < next || ammo <= 0) return;
        next = Time.time + fireRate;
        ammo--;
        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        var hits = Physics.RaycastAll(ray, range);
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        foreach (var hit in hits)
        {
            if (hit.collider.transform.IsChildOf(transform)) continue;
            var h = hit.collider.GetComponentInParent<Health>();
            if (h != null) h.TakeDamage(damage);
            break;
        }
    }

    public void Reload()
    {
        int take = Mathf.Min(magSize - ammo, reserve);
        ammo += take; reserve -= take;
    }
}
