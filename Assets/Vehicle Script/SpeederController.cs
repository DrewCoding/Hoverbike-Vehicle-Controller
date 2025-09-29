using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class SpeederController : MonoBehaviour
{
    Rigidbody rb;               // Vehicle rigidbody
    [SerializeField] Transform suspensionPoint;  // Where the raycast starts (wheel position)
    [SerializeField] Transform VehicleMesh;
    [SerializeField] Transform gravityDir;
    [SerializeField] bool isPlanetary = false;
    [SerializeField] float restLength = 0.5f;
    [SerializeField] float rayLength = 1f;
    [SerializeField] float springStrength = 100f;
    [SerializeField] float damperStrength = 2f;
    [SerializeField] float acceleration = 100f;
    [SerializeField] float gravity = 9.81f;
    [SerializeField] float maxSpeed = 20f; // m/s
    [SerializeField] float deceleration = 50f;
    [SerializeField] float nonDriftGripHandle = 0.95f;
    [SerializeField] float driftGripHandle = 0.4f;
    [SerializeField] float driftVisualSlideAmount = 5f;
    [SerializeField] float breakAmount = 5f;
    [SerializeField] float maxSlopeAngle = 70f;
    [SerializeField] Transform cameraTransform;
    [SerializeField] Transform cameraPivot;

    float vertical = 0;
    float horizontal = 0;
    Quaternion targetRotation = Quaternion.identity;


    [Header("Raycast Settings")]
    [SerializeField] LayerMask groundMask;
    float lastLength;

    float vehicleOrientationSpeed = 10;

    Vector3 gravityDirection = Vector3.zero;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (!isPlanetary) gravityDirection = gravityDir.up;
    }

    private void Update()
    {
        vertical = Input.GetAxisRaw("Vertical");
        horizontal = Input.GetAxisRaw("Horizontal");
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (isPlanetary) gravityDirection = transform.position - gravityDir.position;
        rb.velocity -= gravity * gravityDirection.normalized * Time.deltaTime;

        suspension();
        accelerate();

        cameraPivot.position = transform.position;
        cameraPivot.rotation = Quaternion.FromToRotation(transform.up, gravityDirection) * transform.rotation;
        //KeepUpright(30f, 2f);
    }


    void suspension()
    {
        Ray ray = new Ray(suspensionPoint.position, -suspensionPoint.up);
        Debug.DrawRay(suspensionPoint.position, -suspensionPoint.up * rayLength, Color.green);

        if (Physics.Raycast(ray, out RaycastHit hit, rayLength, groundMask))
        {
            float currentLength = hit.distance;

            // Calculate spring compression (positive if compressed)
            float springOffset = restLength - currentLength;

            // Suspension velocity (rate of change of length)
            float springVelocity = (currentLength - lastLength) / Time.fixedDeltaTime;

            // Calculate spring force (Hooke’s law) + damping force
            float force = (springStrength * springOffset) - (damperStrength * springVelocity);

            Debug.DrawRay(suspensionPoint.position, suspensionPoint.up * force, Color.blue);

            // Apply force at suspension point in the up direction
            rb.AddForceAtPosition(suspensionPoint.up * force, suspensionPoint.position);

            lastLength = currentLength;

            if(Vector3.Angle(hit.normal, gravityDirection) <= maxSlopeAngle)
            {
                targetRotation = Quaternion.FromToRotation(transform.up, hit.normal) * transform.rotation;
                vehicleOrientationSpeed = 7f;
            }
        }
        else
        {
            lastLength = restLength;

            Debug.Log(rb.velocity.magnitude);

            Vector3 downward = (gravityDirection + (VehicleMesh.forward * 0.4f));
            targetRotation = Quaternion.FromToRotation(transform.up, downward) * transform.rotation;
            vehicleOrientationSpeed = isPlanetary ? 7f : 1f;
        }

        Debug.DrawRay(transform.position, (gravityDirection + (VehicleMesh.forward * 0.2f)) * 5f, Color.black);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * vehicleOrientationSpeed);
    }

    Vector3 calculateMovementDirection()
    {
        Vector3 _velocity = Vector3.zero;

        _velocity += Vector3.ProjectOnPlane(cameraTransform.right, -transform.up).normalized * horizontal;
        _velocity += Vector3.ProjectOnPlane(cameraTransform.forward, -transform.up).normalized * vertical;

        return _velocity;
    }

    void accelerate()
    {
        float speed = Vector3.Dot(rb.velocity, VehicleMesh.forward);
        Vector3 accelForce = acceleration * VehicleMesh.forward * calculateMovementDirection().magnitude;
        if (Mathf.Abs(calculateMovementDirection().magnitude) > 0.01f)
        {
            Vector3 finalAccForce = accelForce * Time.fixedDeltaTime;
            Debug.DrawRay(transform.position, 1000f * finalAccForce, Color.red);
            rb.velocity += finalAccForce;
            rb.velocity = Vector3.ClampMagnitude(rb.velocity, maxSpeed);

        }
        else
        {
            if (Mathf.Abs(speed) > 0.1f)
            {
                Vector3 vel = rb.velocity;
                vel = transform.InverseTransformVector(vel);
                vel.y = 0;
                Vector3 decelForce = -transform.TransformVector(vel).normalized * deceleration;
                //Vector3 decelForce = -rb.velocity.normalized * deceleration;

                rb.velocity += decelForce * Time.fixedDeltaTime;
            }
            else
            {
                // Stop residual drift
                Vector3 vel = rb.velocity;
                vel = transform.InverseTransformVector(vel); // local space
                vel.z = 0; // kill forward velocity
                vel.x = 0;
                rb.velocity = transform.TransformVector(vel);
            }
        }

        if (Input.GetKey(KeyCode.LeftShift))
        {
            Vector3 vel = rb.velocity;
            vel = transform.InverseTransformVector(vel); // local space
            vel.z = 0; // kill forward velocity
            vel.x = 0;
            rb.velocity = Vector3.Lerp(rb.velocity, transform.TransformVector(vel), breakAmount * Time.fixedDeltaTime);

        }
    }

    public Vector3 getMovementDirection()
    {
        return calculateMovementDirection();
    }

    public Vector3 getGravityDirection()
    {
        return gravityDirection;
    }
}
