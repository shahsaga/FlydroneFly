using UnityEngine;
using UnityEngine.InputSystem;


public class DroneController : MonoBehaviour
{
    public float maxTilt = 45f;
    public float tiltSpeed = 100f;
    public float rotationSpeed = 90f;
    public float verticalForce = 10f;
    public float verticalDamping = 3f;

    public float currentThrust;
    public float currentAltitude;
    public float currentTilt;

    private Rigidbody rb;
    private float pitch;
    private float roll;
    private float yaw;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
        yaw = transform.eulerAngles.y;
    }

    void FixedUpdate()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;

        float forward = 0;
        float sideways = 0;
        float vertical = 0;
        float rotation = 0;

        if (keyboard.upArrowKey.isPressed) forward = 1;
        if (keyboard.downArrowKey.isPressed) forward = -1;

        if (keyboard.rightArrowKey.isPressed) sideways = 1;
        if (keyboard.leftArrowKey.isPressed) sideways = -1;

        if (keyboard.wKey.isPressed) vertical = 1;
        if (keyboard.sKey.isPressed) vertical = -1;

        if (keyboard.qKey.isPressed) rotation = -1;
        if (keyboard.eKey.isPressed) rotation = 1;

        pitch = Mathf.MoveTowards(
            pitch, forward * maxTilt,
            tiltSpeed * Time.fixedDeltaTime);

        roll = Mathf.MoveTowards(
            roll, -sideways * maxTilt,
            tiltSpeed * Time.fixedDeltaTime);

        yaw += rotation * rotationSpeed * Time.fixedDeltaTime;

        Quaternion targetRotation =
            Quaternion.Euler(pitch, yaw, roll);

        rb.MoveRotation(targetRotation);

        Vector3 thrustDirection =
            rb.rotation * Vector3.up;

        float cosAngle = Mathf.Max(
            Vector3.Dot(thrustDirection, Vector3.up), 0.1f);

        float gravity = Physics.gravity.magnitude;

        float thrust = rb.mass * gravity / cosAngle;

        thrust += vertical * verticalForce;

        thrust -= rb.mass * verticalDamping
            * rb.linearVelocity.y / cosAngle;

        currentThrust = Mathf.Max(0, thrust);

        rb.AddForce(
            thrustDirection * currentThrust,
            ForceMode.Force);

        currentAltitude = rb.position.y;

        currentTilt = Vector3.Angle(
            thrustDirection, Vector3.up);

        Debug.Log("Altitude: " + transform.position.y.ToString("F2") +
        " | Tilt: " + Vector3.Angle(transform.up, Vector3.up).ToString("F2") +
        " | Thrust: " + currentThrust.ToString("F2"));
    }
}