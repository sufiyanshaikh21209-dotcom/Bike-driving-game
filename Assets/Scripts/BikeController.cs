
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class BikeController : MonoBehaviour
{
    public float acceleration = 18f;
    public float maxSpeed = 28f;
    public float steeringSpeed = 75f;
    public float brakePower = 25f;

    private Rigidbody rb;
    private float throttle;
    private float steering;
    private bool braking;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezeRotationX |
                         RigidbodyConstraints.FreezeRotationZ;
    }

    public void SetThrottle(float value)
    {
        throttle = Mathf.Clamp(value, 0f, 1f);
    }

    public void SetSteering(float value)
    {
        steering = Mathf.Clamp(value, -1f, 1f);
    }

    public void SetBrake(bool value)
    {
        braking = value;
    }

    void FixedUpdate()
    {
        float speed = Vector3.Dot(rb.velocity, transform.forward);

        if (throttle > 0 && speed < maxSpeed)
            rb.AddForce(transform.forward * throttle * acceleration,
                        ForceMode.Acceleration);

        if (braking && rb.velocity.sqrMagnitude > 0.1f)
            rb.AddForce(-rb.velocity.normalized * brakePower,
                        ForceMode.Acceleration);

        if (Mathf.Abs(speed) > 0.5f)
            rb.MoveRotation(rb.rotation *
                Quaternion.Euler(0, steering * steeringSpeed *
                Time.fixedDeltaTime, 0));
    }
}
