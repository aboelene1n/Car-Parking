using UnityEngine;
using UnityEngine.SceneManagement;

// Runs the 4 levels in the single "midterm" scene.
// Level 1 is the original lot, untouched. For levels 2-4 the old parked cars / planter are hidden and a new
// layout (parked cars, barriers, cones, pedestrians, a different parking spot) is built when the scene loads.
public class LevelManager : MonoBehaviour
{
    public static LevelManager Instance { get; private set; }
    public static int CurrentLevel { get; private set; } = 1;
    public const int TotalLevels = 4;
    public const string MenuScene = "Main Menu";
    public const string PlayScene = "midterm";
    const string UnlockKey = "Parking.UnlockedLevel";

    [SerializeField] GameObject[] parkedCarPrefabs;
    [SerializeField] GameObject barrierPrefab;
    [SerializeField] GameObject conePrefab;
    [SerializeField] Pedestrian pedestrianPrefab;

    public LevelDef Current { get; private set; }
    public bool IsLastLevel => CurrentLevel == TotalLevels;
    public static int UnlockedLevel => Mathf.Clamp(PlayerPrefs.GetInt(UnlockKey, 1), 1, TotalLevels);

    Transform levelRoot;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        CurrentLevel = 1;
        Instance = null;
    }

    void Awake()
    {
        Instance = this;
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

    public static void UnlockNext()
    {
        if (CurrentLevel < UnlockedLevel || CurrentLevel >= TotalLevels) return;
        PlayerPrefs.SetInt(UnlockKey, CurrentLevel + 1);
        PlayerPrefs.Save();
    }

    public static void LoadLevel(int number)
    {
        CurrentLevel = Mathf.Clamp(number, 1, TotalLevels);
        Load(PlayScene);
    }

    public static void LoadMenu() => Load(MenuScene);

    static void Load(string scene)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(scene);
    }

    void BuildLayout(LevelDef d)
    {
        levelRoot = new GameObject("Level_Objects").transform;

        Hide("Parked_Cars");
        Hide("Lot_Structure");
        GameObject marks = GameObject.Find("Road_Markings");
        if (marks != null)
            foreach (Transform t in marks.transform)
                if (!t.name.StartsWith("Space_Line")) t.gameObject.SetActive(false);

        PlaceSpot(d);
        PlacePlayer(d);

        for (int i = 0; i < d.cars.Length; i++) SpawnParkedCar(d.cars[i], i);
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

    void SpawnParkedCar(CarSpawn c, int index)
    {
        Vector3 position = new Vector3(c.x, 0f, c.z);
        Quaternion rotation = Quaternion.Euler(0f, c.yaw, 0f);
        GameObject prefab = parkedCarPrefabs[index % parkedCarPrefabs.Length];
        GameObject car = Instantiate(prefab, position, rotation, levelRoot);
        car.name = "ParkedCar_" + index;
    }

    void SpawnBarrier(WallBox wall)
    {
        Vector3 position = new Vector3(wall.x, 0.6f, wall.z);
        GameObject barrier = Instantiate(barrierPrefab, position, Quaternion.Euler(0f, wall.yaw, 0f), levelRoot);
        barrier.name = "Barrier";
        barrier.transform.localScale = new Vector3(wall.sizeX, 1.2f, wall.sizeZ);
    }

    void SpawnCone(Vector2 position, int index)
    {
        Vector3 worldPosition = new Vector3(position.x, 0f, position.y);
        GameObject cone = Instantiate(conePrefab, worldPosition, Quaternion.identity, levelRoot);
        cone.name = "Cone_" + index;
    }

    void SpawnPedestrian(PedSpawn route, int index)
    {
        Vector3 from = new Vector3(route.ax, 0f, route.az);
        Vector3 to = new Vector3(route.bx, 0f, route.bz);
        Pedestrian pedestrian = Instantiate(pedestrianPrefab, from, Quaternion.identity, levelRoot);
        pedestrian.name = "Pedestrian_" + index;
        pedestrian.Setup(from, to, route.speed, route.startDelay, index);
    }
}
