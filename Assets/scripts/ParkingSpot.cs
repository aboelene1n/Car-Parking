using UnityEngine;

public class ParkingSpot : MonoBehaviour
{
    public Collider car;              
    public bool parked;
    float stillTime;
    Collider zone; Renderer rend; Rigidbody carRb;

    void Start()
    {
        zone = GetComponent<Collider>();
        rend = GetComponent<Renderer>();
        carRb = car.GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (parked) return;
        Vector3 lo = car.bounds.min, hi = car.bounds.max;
        lo.y = hi.y = zone.bounds.center.y;   
        bool inside = zone.bounds.Contains(lo) && zone.bounds.Contains(hi);

        stillTime = inside && carRb.linearVelocity.magnitude < 0.3f ? stillTime + Time.deltaTime : 0;
        parked = stillTime > 1.5f;
        rend.material.color = parked ? Color.green : inside ? Color.yellow : Color.white;
    }
}
