using System;
using UnityEngine;

public class CrashCounter : MonoBehaviour
{
    public int crashes;
    public bool counting = true;
    public bool hitPedestrian;                 // true as soon as the car touches a pedestrian
    public float crashCooldown = 0.35f;        // ignore extra contacts from the same bump

    // Fired on every counted crash. The bool is true when it was a pedestrian.
    public event Action<bool, Vector3, Vector3> OnCrash;

    float lastCrash = -10f;

    void OnCollisionEnter(Collision c)
    {
        if (!counting || c.gameObject.name == "Ground") return;

        bool pedestrian = c.gameObject.GetComponentInParent<Pedestrian>() != null;
        if (!pedestrian && Time.time - lastCrash < crashCooldown) return;
        lastCrash = Time.time;

        if (pedestrian) hitPedestrian = true;
        else crashes++;

        ContactPoint contact = c.GetContact(0);
        OnCrash?.Invoke(pedestrian, contact.point, contact.normal);
    }
}
