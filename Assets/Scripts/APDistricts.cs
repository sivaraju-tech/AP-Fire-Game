using UnityEngine;

// Andhra Pradesh: 26 districts (approximate centre lat/lon, replace with exact data later).
public static class APDistricts
{
    public struct District { public string name; public float lat, lon; public District(string n, float a, float o){name=n;lat=a;lon=o;} }

    public static readonly District[] All = {
        new District("Srikakulam",18.30f,83.90f), new District("Parvathipuram Manyam",18.78f,83.43f),
        new District("Vizianagaram",18.11f,83.40f), new District("Visakhapatnam",17.72f,83.30f),
        new District("Alluri Sitharama Raju",18.08f,82.67f), new District("Anakapalli",17.69f,83.00f),
        new District("Kakinada",16.99f,82.24f), new District("East Godavari",17.00f,81.78f),
        new District("Konaseema",16.58f,82.00f), new District("Eluru",16.71f,81.10f),
        new District("West Godavari",16.54f,81.52f), new District("NTR",16.51f,80.65f),
        new District("Krishna",16.19f,81.14f), new District("Palnadu",16.23f,80.05f),
        new District("Guntur",16.31f,80.44f), new District("Bapatla",15.90f,80.47f),
        new District("Prakasam",15.50f,80.05f), new District("Nellore",14.44f,79.99f),
        new District("Kurnool",15.83f,78.04f), new District("Nandyal",15.48f,78.48f),
        new District("Anantapur",14.68f,77.60f), new District("Sri Sathya Sai",14.17f,77.81f),
        new District("YSR Kadapa",14.47f,78.82f), new District("Annamayya",14.05f,78.75f),
        new District("Chittoor",13.22f,79.10f), new District("Tirupati",13.63f,79.42f),
    };

    // AP bounding box. 1 Unity unit = 100 m.
    const float MinLat = 12.6f, MinLon = 76.7f;
    public static Vector3 ToWorld(float lat, float lon)
    {
        float x = (lon - MinLon) * 111_320f * Mathf.Cos(15f * Mathf.Deg2Rad) / 100f;
        float z = (lat - MinLat) * 110_574f / 100f;
        return new Vector3(x, 0, z);
    }
}
