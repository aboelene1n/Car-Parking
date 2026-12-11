using UnityEngine;

// A person who walks back and forth between two points.
// Built and configured by LevelManager. Hitting one ends the level (see CrashCounter / GameManager).
[RequireComponent(typeof(Rigidbody))]
public class Pedestrian : MonoBehaviour
{
    public float pauseAtEnds = 0.8f;

    Rigidbody rb;
    Transform visual;
    Vector3 a, b, faceDir = Vector3.forward;
    float speed, startDelay, waitTimer, walkClock;
    bool towardB = true, moving;

    public void Setup(Vector3 from, Vector3 to, float walkSpeed, float delay, Transform visualRoot)
    {
        a = from; b = to; speed = walkSpeed; startDelay = delay; visual = visualRoot;
        Vector3 d = to - from; d.y = 0f;
        if (d.sqrMagnitude > 0.001f) faceDir = d.normalized;
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
    }

    void FixedUpdate()
    {
        moving = false;
        if (startDelay > 0f) { startDelay -= Time.fixedDeltaTime; return; }
        if (waitTimer > 0f) { waitTimer -= Time.fixedDeltaTime; return; }

        Vector3 target = towardB ? b : a;
        Vector3 to = target - rb.position; to.y = 0f;
        float step = speed * Time.fixedDeltaTime;

        if (to.magnitude <= step)
        {
            rb.MovePosition(new Vector3(target.x, rb.position.y, target.z));
            towardB = !towardB;
            waitTimer = pauseAtEnds;
        }
        else
        {
            faceDir = to.normalized;
            rb.MovePosition(rb.position + faceDir * step);
            moving = true;
        }
    }

    void Update()
    {
        if (visual == null) return;
        if (faceDir.sqrMagnitude > 0.001f)
            visual.rotation = Quaternion.Slerp(visual.rotation, Quaternion.LookRotation(faceDir), 10f * Time.deltaTime);
        if (moving) walkClock += Time.deltaTime * speed * 3f;
        float bob = moving ? Mathf.Abs(Mathf.Sin(walkClock)) * 0.06f : 0f;
        visual.localPosition = new Vector3(0f, bob, 0f);
    }
}
