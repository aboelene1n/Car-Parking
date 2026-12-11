using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ParkingSpot : MonoBehaviour
{
    public Collider car;
    public bool parked;
    [SerializeField] ParticleSystem successEffect;

    public bool Overlapping { get; private set; }
    public bool FullyInside { get; private set; }
    public float Progress => Mathf.Clamp01(stillTime / HoldSeconds);
    const float HoldSeconds = 1.5f;
    const float SpeedLimit = 0.3f;
    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");

    float stillTime;
    BoxCollider zone;
    Renderer surface;
    Rigidbody carBody;
    MaterialPropertyBlock properties;

    void Awake()
    {
        zone = GetComponent<BoxCollider>();
        surface = GetComponent<Renderer>();
        carBody = car.attachedRigidbody;
        properties = new MaterialPropertyBlock();
        zone.isTrigger = true;
        // The painted mesh is shallow. Raise the volume to cover the full height of the car.
        float localHeight = 2f / Mathf.Abs(transform.lossyScale.y);
        zone.size = new Vector3(zone.size.x, localHeight, zone.size.z);
        zone.center = new Vector3(zone.center.x, localHeight * 0.45f, zone.center.z);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other == car) Overlapping = true;
    }

    void OnTriggerExit(Collider other)
    {
        if (other == car) Overlapping = false;
    }

    void Update()
    {
        if (parked) return;
        Bounds carBounds = car.bounds;
        Bounds bay = zone.bounds;
        Vector3 nearest = carBounds.min;
        Vector3 farthest = carBounds.max;
        nearest.y = farthest.y = bay.center.y;
        FullyInside = Overlapping && bay.Contains(nearest) && bay.Contains(farthest);

        Vector3 speed = carBody.linearVelocity;
        speed.y = 0f;
        stillTime = FullyInside && speed.sqrMagnitude < SpeedLimit * SpeedLimit ? stillTime + Time.deltaTime : 0f;
        parked = stillTime >= HoldSeconds;

        Color ready = new Color(0.16f, 0.68f, 0.63f);
        Color aligning = new Color(0.96f, 0.68f, 0.23f);
        Color confirmed = new Color(0.35f, 0.95f, 0.52f);
        Color color = parked ? confirmed : Overlapping ? Color.Lerp(aligning, confirmed, Progress) : ready;
        float pulse = !Overlapping ? 0.88f + 0.12f * Mathf.Sin(Time.time * 3f) : 1f;
        properties.SetColor(BaseColor, color * pulse);
        surface.SetPropertyBlock(properties);
    }

    public void PlaySuccess()
    {
        if (successEffect == null) return;
        Instantiate(successEffect, transform.position + Vector3.up * 0.6f, Quaternion.LookRotation(Vector3.up, Vector3.forward));
    }
}
