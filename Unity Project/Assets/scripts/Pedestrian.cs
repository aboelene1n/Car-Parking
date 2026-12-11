using UnityEngine;

// A person who walks back and forth between two points.
// Built and configured by LevelManager. Hitting one ends the level (see CrashCounter / GameManager).
[RequireComponent(typeof(Rigidbody))]
public class Pedestrian : MonoBehaviour
{
    public float pauseAtEnds = 0.8f;

    Rigidbody rb;
    [SerializeField] Transform visual;
    [SerializeField] Animator animator;
    [SerializeField] Renderer shirt;
    static readonly int Moving = Animator.StringToHash("Moving");
    static readonly int BaseColor = Shader.PropertyToID("_BaseColor");
    static readonly Color[] Shirts =
    {
        new Color(0.85f, 0.28f, 0.17f), new Color(0.2f, 0.46f, 0.85f),
        new Color(0.95f, 0.73f, 0.16f), new Color(0.2f, 0.7f, 0.35f)
    };
    Vector3 a, b, faceDir = Vector3.forward;
    float speed, startDelay, waitTimer;
    bool towardB = true, moving;

    public void Setup(Vector3 from, Vector3 to, float walkSpeed, float delay, int colorIndex)
    {
        a = from; b = to; speed = walkSpeed; startDelay = delay;
        Vector3 d = to - from; d.y = 0f;
        if (d.sqrMagnitude > 0.001f) faceDir = d.normalized;
        visual.rotation = Quaternion.LookRotation(faceDir);
        MaterialPropertyBlock properties = new MaterialPropertyBlock();
        properties.SetColor(BaseColor, Shirts[colorIndex % Shirts.Length]);
        shirt.SetPropertyBlock(properties);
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
        visual.rotation = Quaternion.Slerp(visual.rotation, Quaternion.LookRotation(faceDir), 10f * Time.deltaTime);
        animator.SetBool(Moving, moving);
        animator.speed = speed / 1.7f;
    }
}
