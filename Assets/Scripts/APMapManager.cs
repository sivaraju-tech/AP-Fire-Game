using UnityEngine;

// Builds a simple AP overview map: ground + a labelled pillar per district.
// Drop on an empty GameObject. Replace the ground with real terrain (DEM) later.
public class APMapManager : MonoBehaviour
{
    public Transform player;
    public string startDistrict = "Guntur";
    public Material groundMaterial;

    void Start()
    {
        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "AP_Ground";
        ground.transform.position = APDistricts.ToWorld(16f, 80.5f);
        ground.transform.localScale = new Vector3(1000f, 1, 900f);
        if (groundMaterial) ground.GetComponent<Renderer>().sharedMaterial = groundMaterial;

        foreach (var d in APDistricts.All)
        {
            Vector3 p = APDistricts.ToWorld(d.lat, d.lon);
            var pillar = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pillar.name = "District_" + d.name;
            pillar.transform.position = p + Vector3.up * 5f;
            pillar.transform.localScale = new Vector3(2, 5, 2);
            var label = new GameObject("Label").AddComponent<TextMesh>();
            label.transform.SetParent(pillar.transform, false);
            label.transform.localPosition = new Vector3(0, 1.5f, 0);
            label.text = d.name; label.characterSize = 0.6f; label.anchor = TextAnchor.LowerCenter;
        }

        foreach (var d in APDistricts.All)
            if (d.name == startDistrict && player)
            {
                var cc = player.GetComponent<CharacterController>();
                if (cc) cc.enabled = false;
                player.position = APDistricts.ToWorld(d.lat, d.lon) + new Vector3(0, 2, -10);
                if (cc) cc.enabled = true;
            }
    }
}
