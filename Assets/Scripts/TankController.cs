using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class TankController : MonoBehaviour
{
    public float moveSpeed = 6f;
    public float rotateSpeed = 90f;

    private Rigidbody rb;

    private bool forward;
    private bool backward;
    private bool left;
    private bool right;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;
    }

    void FixedUpdate()
    {
        float movement = (forward ? 1 : 0) - (backward ? 1 : 0);
        float rotation = (right ? 1 : 0) - (left ? 1 : 0);

        Vector3 direction = transform.forward * movement;
        rb.MovePosition(rb.position +
            direction * moveSpeed * Time.fixedDeltaTime);

        Quaternion turn = Quaternion.Euler(
            0, rotation * rotateSpeed * Time.fixedDeltaTime, 0);

        rb.MoveRotation(rb.rotation * turn);
    }

    public void HoldForward(bool value) { forward = value; }
    public void HoldBackward(bool value) { backward = value; }
    public void HoldLeft(bool value) { left = value; }
    public void HoldRight(bool value) { right = value; }
}
