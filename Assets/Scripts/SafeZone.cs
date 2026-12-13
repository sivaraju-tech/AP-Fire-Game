using UnityEngine;

// Battle-royale shrinking circle. Players outside take damage.
public class SafeZone : MonoBehaviour
{
    public Transform visual;             // cylinder, scaled to diameter
    public float startRadius = 500f;
    public float[] stageRadii = { 300f, 150f, 60f, 15f };
    public float waitTime = 60f;
    public float shrinkTime = 40f;
    public float damagePerSecond = 5f;

    int stage = -1;
    float timer, from, to;
    bool shrinking;
    public float Radius { get; private set; }

    void Start() { Radius = startRadius; timer = waitTime; Apply(); }

    void Update()
    {
        timer -= Time.deltaTime;
        if (!shrinking && timer <= 0 && stage + 1 < stageRadii.Length)
        {
            stage++; shrinking = true; timer = shrinkTime; from = Radius; to = stageRadii[stage];
        }
        else if (shrinking)
        {
            Radius = Mathf.Lerp(to, from, Mathf.Max(0, timer / shrinkTime));
            if (timer <= 0) { shrinking = false; timer = waitTime; Radius = to; }
        }
        Apply();

        foreach (var h in FindObjectsByType<Health>(FindObjectsSortMode.None))
        {
            Vector3 d = h.transform.position - transform.position; d.y = 0;
            if (d.magnitude > Radius) h.TakeDamage(damagePerSecond * Time.deltaTime);
        }
    }

    void Apply()
    {
        if (visual) visual.localScale = new Vector3(Radius * 2f, 200f, Radius * 2f);
    }
}
