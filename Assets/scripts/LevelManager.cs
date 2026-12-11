using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Runs the 4 levels in the single "midterm" scene.
// Level 1 is the original lot, untouched. For levels 2-4 the old parked cars / planter are hidden and a new
// layout (parked cars, barriers, cones, pedestrians, a different parking spot) is built when the scene loads.
// The current level number is kept in a static variable, so it survives the scene reload.
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    public static int CurrentLevel = 1;
    public const int TotalLevels = 4;

    [Tooltip("Press 1-4 to jump straight to a level. Handy for testing - untick it for the final game.")]
    public bool allowLevelSkipKeys = true;
    [Tooltip("Seconds to wait after parking before the next level loads.")]
    public float nextLevelDelay = 2.5f;

    public LevelDef Current { get; private set; }
    public bool IsLastLevel { get { return CurrentLevel >= TotalLevels; } }

    readonly Dictionary<string, Material> mats = new Dictionary<string, Material>();
    Transform levelRoot;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() { CurrentLevel = 1; }

    void Awake()
    {
        Instance = this;
        CurrentLevel = Mathf.Clamp(CurrentLevel, 1, TotalLevels);
        Current = LevelData.Get(CurrentLevel);

        if (Current.customLayout) BuildLayout(Current);

        GameManager gm = FindFirstObjectByType<GameManager>();
        if (gm != null)
        {
            gm.maxCrashes = Current.maxCrashes;
            gm.timeLimit = Current.timeLimit;
        }
    }

    void OnDestroy() { if (Instance == this) Instance = null; }

    void Update()
    {
        if (!allowLevelSkipKeys) return;
        for (int i = 1; i <= TotalLevels; i++)
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha0 + i))) GoToLevel(i);
    }

    // ------------------------------------------------------------------ level flow
    public void NextLevel() { CurrentLevel = Mathf.Min(CurrentLevel + 1, TotalLevels); Reload(); }
    public void RestartGame() { CurrentLevel = 1; Reload(); }
    public void GoToLevel(int n) { CurrentLevel = Mathf.Clamp(n, 1, TotalLevels); Reload(); }
    static void Reload() { SceneManager.LoadScene(SceneManager.GetActiveScene().name); }

    // ------------------------------------------------------------------ building a level
    void BuildLayout(LevelDef d)
    {
        CacheMaterials();
        levelRoot = new GameObject("Level_Objects").transform;

        // keep the old parked cars as templates (different colours), then hide the old lot
        List<GameObject> templates = new List<GameObject>();
        GameObject parked = GameObject.Find("Parked_Cars");
        if (parked != null)
            foreach (Transform t in parked.transform) templates.Add(t.gameObject);

        Hide("Parked_Cars");
        Hide("Lot_Structure");
        GameObject marks = GameObject.Find("Road_Markings");
        if (marks != null)
            foreach (Transform t in marks.transform)
                if (!t.name.StartsWith("Space_Line")) t.gameObject.SetActive(false);

        PlaceSpot(d);
        PlacePlayer(d);

        for (int i = 0; i < d.cars.Length; i++) SpawnParkedCar(d.cars[i], i, templates);
        for (int i = 0; i < d.walls.Length; i++) SpawnBarrier(d.walls[i]);
        for (int i = 0; i < d.cones.Length; i++) SpawnCone(d.cones[i], i);
        for (int i = 0; i < d.peds.Length; i++) SpawnPedestrian(d.peds[i], i);

        Physics.SyncTransforms();
    }

    static void Hide(string objectName)
    {
        GameObject go = GameObject.Find(objectName);
        if (go != null) go.SetActive(false);
    }

    void PlaceSpot(LevelDef d)
    {
        GameObject spot = GameObject.Find("ParkingSpot");
        if (spot == null) return;

        Vector3 s = spot.transform.localScale;
        float shortSide = Mathf.Min(s.x, s.z), longSide = Mathf.Max(s.x, s.z);   // 2.6 x 5

        spot.transform.position = new Vector3(d.spotX, 0.02f, d.spotZ);
        spot.transform.localScale = d.spotAlongX ? new Vector3(longSide, s.y, shortSide) : new Vector3(shortSide, s.y, longSide);

        Vector3 back = d.spotAlongX ? new Vector3(d.backSign, 0f, 0f) : new Vector3(0f, 0f, d.backSign);
        Vector3 centre = new Vector3(d.spotX, 0f, d.spotZ);

        // hazard curb behind the spot
        GameObject curb = GameObject.Find("BackCurb");
        if (curb != null)
        {
            Vector3 p = centre + back * (longSide * 0.5f + 0.5f); p.y = 0.5f;
            curb.transform.position = p;
            curb.transform.localScale = d.spotAlongX ? new Vector3(1f, 1f, 4f) : new Vector3(4f, 1f, 1f);
        }

        // painted lines around the spot
        float side = shortSide * 0.5f + 0.075f, end = longSide * 0.5f + 0.075f;
        if (d.spotAlongX)
        {
            Line("Space_Line_Left",  d.spotX, d.spotZ - side, longSide + 0.15f, 0.15f);
            Line("Space_Line_Right", d.spotX, d.spotZ + side, longSide + 0.15f, 0.15f);
            Line("Space_Line_Front", d.spotX - d.backSign * end, d.spotZ, 0.15f, shortSide + 0.3f);
        }
        else
        {
            Line("Space_Line_Left",  d.spotX - side, d.spotZ, 0.15f, longSide + 0.15f);
            Line("Space_Line_Right", d.spotX + side, d.spotZ, 0.15f, longSide + 0.15f);
            Line("Space_Line_Front", d.spotX, d.spotZ - d.backSign * end, shortSide + 0.3f, 0.15f);
        }
    }

    static void Line(string objectName, float x, float z, float sizeX, float sizeZ)
    {
        GameObject go = GameObject.Find(objectName);
        if (go == null) return;
        go.transform.position = new Vector3(x, 0.012f, z);
        go.transform.rotation = Quaternion.identity;
        go.transform.localScale = new Vector3(sizeX, 0.01f, sizeZ);
    }

    void PlacePlayer(LevelDef d)
    {
        GameObject car = GameObject.Find("Car");
        if (car == null) return;
        Vector3 pos = new Vector3(d.carX, 0.5f, d.carZ);
        Quaternion rot = Quaternion.Euler(0f, d.carYaw, 0f);
        car.transform.SetPositionAndRotation(pos, rot);
        Rigidbody rb = car.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.position = pos; rb.rotation = rot;
            rb.linearVelocity = Vector3.zero; rb.angularVelocity = Vector3.zero;
        }
    }

    void SpawnParkedCar(CarSpawn c, int index, List<GameObject> templates)
    {
        Vector3 pos = new Vector3(c.x, 0f, c.z);
        Quaternion rot = Quaternion.Euler(0f, c.yaw, 0f);
        GameObject car;

        if (templates.Count > 0)
        {
            car = Instantiate(templates[index % templates.Count], pos, rot, levelRoot);
        }
        else
        {
            // fallback if the original parked cars were deleted: a plain box with the same collider size
            car = GameObject.CreatePrimitive(PrimitiveType.Cube);
            car.transform.SetParent(levelRoot, false);
            car.transform.SetPositionAndRotation(pos + Vector3.up * 0.5f, rot);
            car.transform.localScale = new Vector3(1.78f, 1f, 3.96f);
            car.GetComponent<Renderer>().sharedMaterial = GetMat("CarSilver", Color.gray);
        }
        car.name = "ParkedCar_" + index;
    }

    void SpawnBarrier(WallBox w)
    {
        GameObject g = GameObject.CreatePrimitive(PrimitiveType.Cube);
        g.name = "Barrier";
        g.transform.SetParent(levelRoot, false);
        g.transform.SetPositionAndRotation(new Vector3(w.x, 0.6f, w.z), Quaternion.Euler(0f, w.yaw, 0f));
        g.transform.localScale = new Vector3(w.sizeX, 1.2f, w.sizeZ);
        g.GetComponent<Renderer>().sharedMaterial = GetMat("LotWall", new Color(0.7f, 0.7f, 0.7f));
    }

    void SpawnCone(Vector2 p, int index)
    {
        GameObject root = new GameObject("Cone_" + index);
        root.transform.SetParent(levelRoot, false);
        root.transform.position = new Vector3(p.x, 0f, p.y);

        BoxCollider col = root.AddComponent<BoxCollider>();
        col.size = new Vector3(0.6f, 0.8f, 0.6f);
        col.center = new Vector3(0f, 0.4f, 0f);

        Material orange = GetMat("CarOrange", new Color(1f, 0.45f, 0.05f));
        Material white = GetMat("PaintWhite", Color.white);
        Part(root.transform, PrimitiveType.Cube, new Vector3(0f, 0.03f, 0f), new Vector3(0.6f, 0.06f, 0.6f), orange);
        Part(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.2f, 0f), new Vector3(0.46f, 0.14f, 0.46f), orange);
        Part(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.43f, 0f), new Vector3(0.32f, 0.12f, 0.32f), white);
        Part(root.transform, PrimitiveType.Cylinder, new Vector3(0f, 0.65f, 0f), new Vector3(0.18f, 0.12f, 0.18f), orange);
    }

    void SpawnPedestrian(PedSpawn p, int index)
    {
        GameObject root = new GameObject("Pedestrian_" + index);
        root.transform.SetParent(levelRoot, false);
        root.transform.position = new Vector3(p.ax, 0f, p.az);

        Rigidbody rb = root.AddComponent<Rigidbody>();
        rb.isKinematic = true;
        CapsuleCollider col = root.AddComponent<CapsuleCollider>();
        col.radius = 0.35f; col.height = 1.8f; col.center = new Vector3(0f, 0.9f, 0f);

        Transform visual = new GameObject("Visual").transform;
        visual.SetParent(root.transform, false);

        Color[] shirts = { new Color(0.85f, 0.15f, 0.15f), new Color(0.15f, 0.4f, 0.85f), new Color(0.95f, 0.8f, 0.1f), new Color(0.2f, 0.7f, 0.35f) };
        Material shirt = Tinted(shirts[index % shirts.Length]);
        Material pants = Tinted(new Color(0.15f, 0.17f, 0.25f));
        Material skin = Tinted(new Color(0.93f, 0.74f, 0.58f));

        Part(visual, PrimitiveType.Capsule, new Vector3(0f, 0.3f, 0f), new Vector3(0.45f, 0.3f, 0.35f), pants);
        Part(visual, PrimitiveType.Capsule, new Vector3(0f, 0.85f, 0f), new Vector3(0.6f, 0.4f, 0.4f), shirt);
        Part(visual, PrimitiveType.Sphere, new Vector3(0f, 1.5f, 0f), new Vector3(0.32f, 0.32f, 0.32f), skin);

        Pedestrian ped = root.AddComponent<Pedestrian>();
        ped.Setup(new Vector3(p.ax, 0f, p.az), new Vector3(p.bx, 0f, p.bz), p.speed, p.startDelay, visual);
    }

    // ------------------------------------------------------------------ helpers
    static GameObject Part(Transform parent, PrimitiveType type, Vector3 localPos, Vector3 scale, Material mat)
    {
        GameObject g = GameObject.CreatePrimitive(type);
        Destroy(g.GetComponent<Collider>());       // the parent owns the collider
        g.transform.SetParent(parent, false);
        g.transform.localPosition = localPos;
        g.transform.localScale = scale;
        g.GetComponent<Renderer>().sharedMaterial = mat;
        return g;
    }

    void CacheMaterials()
    {
        foreach (Renderer r in FindObjectsByType<Renderer>(FindObjectsInactive.Include, FindObjectsSortMode.None))
            foreach (Material m in r.sharedMaterials)
                if (m != null && !mats.ContainsKey(m.name)) mats[m.name] = m;
    }

    // re-use one of the project's own materials, or make a plain one if it can't be found
    Material GetMat(string materialName, Color fallbackColor)
    {
        Material m;
        if (mats.TryGetValue(materialName, out m)) return m;

        Shader sh = Shader.Find("Universal Render Pipeline/Lit");
        if (sh == null) sh = Shader.Find("Standard");
        m = new Material(sh);
        m.color = fallbackColor;
        mats[materialName] = m;
        return m;
    }

    Material Tinted(Color c)
    {
        Material m = new Material(GetMat("CarWhite", Color.white));
        m.color = c;
        return m;
    }
}
