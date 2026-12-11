using UnityEngine;

// AUTO-GENERATED level layouts for levels 2-4 (level 1 is the original scene, untouched).
// Every layout was checked with a path-finding solver to make sure a car can really reach the spot.
// All numbers are world units (metres). Yaw 0 = facing +Z (north), 90 = facing +X (east).

public struct CarSpawn
{
    public float x, z, yaw;
    public CarSpawn(float x, float z, float yaw) { this.x = x; this.z = z; this.yaw = yaw; }
}

public struct WallBox
{
    public float x, z, sizeX, sizeZ, yaw;
    public WallBox(float x, float z, float sizeX, float sizeZ, float yaw)
    { this.x = x; this.z = z; this.sizeX = sizeX; this.sizeZ = sizeZ; this.yaw = yaw; }
}

public struct PedSpawn
{
    public float ax, az, bx, bz, speed, startDelay;
    public PedSpawn(float ax, float az, float bx, float bz, float speed, float startDelay)
    { this.ax = ax; this.az = az; this.bx = bx; this.bz = bz; this.speed = speed; this.startDelay = startDelay; }
}

public class LevelDef
{
    public string name;
    public float timeLimit;
    public int maxCrashes;
    public bool customLayout;             // false = keep the original scene as it is (level 1)
    public float carX, carZ, carYaw;      // where the player starts
    public float spotX, spotZ;            // centre of the parking spot
    public bool spotAlongX;               // true = the long side of the spot runs along X
    public int backSign;                  // which way the back (curb) of the spot is: +1 / -1 along its long axis
    public CarSpawn[] cars = new CarSpawn[0];
    public WallBox[] walls = new WallBox[0];
    public Vector2[] cones = new Vector2[0];
    public PedSpawn[] peds = new PedSpawn[0];
}

public static class LevelData
{
    public static LevelDef Get(int level)
    {
        switch (level)
        {
            case 2: return Level2();
            case 3: return Level3();
            case 4: return Level4();
            default: return Level1();
        }
    }

    // Level 1: the original lot, nothing is moved. Only the timer is added.
    static LevelDef Level1()
    {
        return new LevelDef { name = "Warm-Up", timeLimit = 60f, maxCrashes = 3, customLayout = false };
    }

    static LevelDef Level2()
    {
        var d = new LevelDef { name = "The Alley", timeLimit = 75f, maxCrashes = 3, customLayout = true,
            carX = -11f, carZ = -10.5f, carYaw = 90f, spotX = 9.5f, spotZ = 10.5f, spotAlongX = false, backSign = 1 };
        d.cars = new CarSpawn[] {
            new CarSpawn(7.25f, 10.5f, 0f),
            new CarSpawn(11.75f, 10.5f, 0f),
            new CarSpawn(7.25f, 6.2f, 0f),
            new CarSpawn(11.75f, 6.2f, 0f),
            new CarSpawn(7.25f, 1.9f, 0f),
            new CarSpawn(11.75f, 1.9f, 0f),
            new CarSpawn(7.25f, -2.4f, 0f),
            new CarSpawn(11.75f, -2.4f, 0f),
            new CarSpawn(-13.2f, -4f, 0f),
            new CarSpawn(-13.2f, 0.3f, 0f),
            new CarSpawn(-13.2f, 4.6f, 0f),
            new CarSpawn(-13.2f, 8.9f, 0f),
            new CarSpawn(-9f, 12.2f, 180f),
            new CarSpawn(-6.5f, 12.2f, 180f),
            new CarSpawn(-4f, 12.2f, 180f),
        };
        d.walls = new WallBox[] {
        };
        d.cones = new Vector2[] {
            new Vector2(1f, -7.5f),
            new Vector2(-3f, -12.5f),
            new Vector2(3.5f, -12.5f),
        };
        d.peds = new PedSpawn[] {
        };
        return d;
    }

    static LevelDef Level3()
    {
        var d = new LevelDef { name = "The Bend", timeLimit = 80f, maxCrashes = 3, customLayout = true,
            carX = 10f, carZ = -12f, carYaw = 0f, spotX = -10f, spotZ = -2.5f, spotAlongX = false, backSign = -1 };
        d.cars = new CarSpawn[] {
        };
        d.walls = new WallBox[] {
            new WallBox(8.05f, -0.532f, 0.4f, 13.056f, 0f),
            new WallBox(8.031f, 6.232f, 0.4f, 0.713f, -3.75f),
            new WallBox(7.96f, 6.788f, 0.4f, 0.649f, -11.25f),
            new WallBox(7.823f, 7.298f, 0.4f, 0.649f, -18.75f),
            new WallBox(7.621f, 7.786f, 0.4f, 0.649f, -26.25f),
            new WallBox(7.357f, 8.243f, 0.4f, 0.649f, -33.75f),
            new WallBox(7.035f, 8.662f, 0.4f, 0.649f, -41.25f),
            new WallBox(6.662f, 9.035f, 0.4f, 0.649f, -48.75f),
            new WallBox(6.243f, 9.357f, 0.4f, 0.649f, -56.25f),
            new WallBox(5.786f, 9.621f, 0.4f, 0.649f, -63.75f),
            new WallBox(5.298f, 9.823f, 0.4f, 0.649f, -71.25f),
            new WallBox(4.788f, 9.96f, 0.4f, 0.649f, -78.75f),
            new WallBox(4.232f, 10.031f, 0.4f, 0.713f, -86.25f),
            new WallBox(0f, 10.05f, 0.4f, 7.992f, -90f),
            new WallBox(-4.232f, 10.031f, 0.4f, 0.713f, -93.75f),
            new WallBox(-4.788f, 9.96f, 0.4f, 0.649f, -101.25f),
            new WallBox(-5.298f, 9.823f, 0.4f, 0.649f, -108.75f),
            new WallBox(-5.786f, 9.621f, 0.4f, 0.649f, -116.25f),
            new WallBox(-6.243f, 9.357f, 0.4f, 0.649f, -123.75f),
            new WallBox(-6.662f, 9.035f, 0.4f, 0.649f, -131.25f),
            new WallBox(-7.035f, 8.662f, 0.4f, 0.649f, -138.75f),
            new WallBox(-7.357f, 8.243f, 0.4f, 0.649f, -146.25f),
            new WallBox(-7.621f, 7.786f, 0.4f, 0.649f, -153.75f),
            new WallBox(-7.823f, 7.298f, 0.4f, 0.649f, -161.25f),
            new WallBox(-7.96f, 6.788f, 0.4f, 0.649f, -168.75f),
            new WallBox(-8.031f, 6.232f, 0.4f, 0.713f, -176.25f),
            new WallBox(-8.05f, 0.468f, 0.4f, 11.056f, 180f),
            new WallBox(11.95f, -0.468f, 0.4f, 13.184f, 0f),
            new WallBox(11.918f, 6.551f, 0.4f, 1.096f, -3.75f),
            new WallBox(11.785f, 7.548f, 0.4f, 1.16f, -11.25f),
            new WallBox(11.516f, 8.551f, 0.4f, 1.16f, -18.75f),
            new WallBox(11.119f, 9.511f, 0.4f, 1.16f, -26.25f),
            new WallBox(10.6f, 10.41f, 0.4f, 1.16f, -33.75f),
            new WallBox(9.967f, 11.233f, 0.4f, 1.16f, -41.25f),
            new WallBox(9.233f, 11.967f, 0.4f, 1.16f, -48.75f),
            new WallBox(8.41f, 12.6f, 0.4f, 1.16f, -56.25f),
            new WallBox(7.511f, 13.119f, 0.4f, 1.16f, -63.75f),
            new WallBox(6.551f, 13.516f, 0.4f, 1.16f, -71.25f),
            new WallBox(5.548f, 13.785f, 0.4f, 1.16f, -78.75f),
            new WallBox(4.551f, 13.918f, 0.4f, 1.096f, -86.25f),
            new WallBox(0f, 13.95f, 0.4f, 8.248f, -90f),
            new WallBox(-4.551f, 13.918f, 0.4f, 1.096f, -93.75f),
            new WallBox(-5.548f, 13.785f, 0.4f, 1.16f, -101.25f),
            new WallBox(-6.551f, 13.516f, 0.4f, 1.16f, -108.75f),
            new WallBox(-7.511f, 13.119f, 0.4f, 1.16f, -116.25f),
            new WallBox(-8.41f, 12.6f, 0.4f, 1.16f, -123.75f),
            new WallBox(-9.233f, 11.967f, 0.4f, 1.16f, -131.25f),
            new WallBox(-9.967f, 11.233f, 0.4f, 1.16f, -138.75f),
            new WallBox(-10.6f, 10.41f, 0.4f, 1.16f, -146.25f),
            new WallBox(-11.119f, 9.511f, 0.4f, 1.16f, -153.75f),
            new WallBox(-11.516f, 8.551f, 0.4f, 1.16f, -161.25f),
            new WallBox(-11.785f, 7.548f, 0.4f, 1.16f, -168.75f),
            new WallBox(-11.918f, 6.551f, 0.4f, 1.096f, -176.25f),
            new WallBox(-11.95f, 0.532f, 0.4f, 11.184f, 180f),
        };
        d.cones = new Vector2[] {
        };
        d.peds = new PedSpawn[] {
            new PedSpawn(4f, -9f, 13.3f, -9f, 1.6f, 0f),
            new PedSpawn(13.3f, -9f, 4f, -9f, 2f, 2.5f),
        };
        return d;
    }

    static LevelDef Level4()
    {
        var d = new LevelDef { name = "Rush Hour", timeLimit = 100f, maxCrashes = 3, customLayout = true,
            carX = 11f, carZ = -11.5f, carYaw = 270f, spotX = -11f, spotZ = 11f, spotAlongX = true, backSign = -1 };
        d.cars = new CarSpawn[] {
            new CarSpawn(-4.4f, -3.5f, 0f),
            new CarSpawn(-2.1f, -3.5f, 0f),
            new CarSpawn(0.2f, -3.5f, 0f),
            new CarSpawn(2.5f, -3.5f, 0f),
            new CarSpawn(4.8f, -3.5f, 0f),
            new CarSpawn(7.1f, -3.5f, 0f),
            new CarSpawn(9.4f, -3.5f, 0f),
            new CarSpawn(11.7f, -3.5f, 0f),
            new CarSpawn(14f, -3.5f, 0f),
            new CarSpawn(-13.4f, 5f, 0f),
            new CarSpawn(-11.1f, 5f, 0f),
            new CarSpawn(-8.8f, 5f, 0f),
            new CarSpawn(-6.5f, 5f, 0f),
            new CarSpawn(-4.2f, 5f, 0f),
            new CarSpawn(-1.9f, 5f, 0f),
            new CarSpawn(0.4f, 5f, 0f),
            new CarSpawn(2.7f, 5f, 0f),
            new CarSpawn(5f, 5f, 0f),
            new CarSpawn(-11f, 13.25f, 90f),
            new CarSpawn(-11f, 8.75f, 90f),
            new CarSpawn(1.5f, 13.2f, 180f),
            new CarSpawn(4f, 13.2f, 180f),
        };
        d.walls = new WallBox[] {
        };
        d.cones = new Vector2[] {
            new Vector2(6f, -8.8f),
            new Vector2(0f, -11.8f),
            new Vector2(-5.5f, -8.6f),
            new Vector2(-4.5f, 9f),
        };
        d.peds = new PedSpawn[] {
            new PedSpawn(7f, 5.2f, 13.8f, 5.2f, 1.7f, 0f),
            new PedSpawn(4.5f, 8.4f, 4.5f, 13.6f, 1.6f, 1f),
            new PedSpawn(-1.5f, -13.6f, -1.5f, -6.4f, 1.8f, 0.5f),
        };
        return d;
    }
}
