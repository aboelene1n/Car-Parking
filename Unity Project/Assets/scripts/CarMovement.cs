using UnityEngine;


public class CarMovement : MonoBehaviour
{
    public float speed = 6, turn = 90;
    public bool canDrive = true;
    Rigidbody rb;

    void Start() { rb = GetComponent<Rigidbody>(); }

    void FixedUpdate()
    {
        if (!canDrive)
        {
            rb.linearVelocity = Vector3.up * rb.linearVelocity.y;
            rb.angularVelocity = Vector3.zero;
            return;
        }
        float v = Input.GetAxis("Vertical"), h = Input.GetAxis("Horizontal");
        rb.linearVelocity = transform.forward * v * speed + Vector3.up * rb.linearVelocity.y;
        rb.MoveRotation(rb.rotation * Quaternion.Euler(0, h * turn * v * Time.fixedDeltaTime, 0));
    }
}
