using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class VehicleController : MonoBehaviour
{
    Rigidbody rb;               // Vehicle rigidbody
    public Transform suspensionPoint;  // Where the raycast starts (wheel position)
    public Transform VehicleMesh;
    public float restLength = 0.5f;    
    public float rayLength = 1f;
    public float springStrength = 100f;
    public float damperStrength = 2f;
    public float acceleration = 100f;
    public float deceleration = 50f;
    public float normalSteeringStrength = 60f;
    public float driftSteeringStrength = 100f;
    public float maxSpeed = 20f; // m/s
    public float gravity = 9.81f;
    public float nonDriftGripHandle = 0.95f;
    public float driftGripHandle = 0.4f;
    public float driftVisualSlideAmount = 5f;
    public float breakAmount = 5f;
    float vertical = 0;
    float horizontal = 0;
    float lastInput = 0;
    float breaks;

    [Header("Raycast Settings")]
    public LayerMask groundMask;

    float lastLength;
    float steeringStrength;

    float currentSteer;  // smooth steering accumulator
    public float steerAcceleration = 5f;  // how fast steering builds up
    public float steerDeceleration = 5f;  // how fast it recenters

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        lastInput = vertical;
    }

    private void Update()
    {
        vertical = Input.GetAxisRaw("Vertical");
        horizontal = Input.GetAxisRaw("Horizontal");
    }

    void FixedUpdate()
    {
        float grip = Input.GetKey(KeyCode.LeftControl) ? driftGripHandle : nonDriftGripHandle;
        suspension();
        accelerate();
        if (Input.GetKey(KeyCode.LeftControl))
        {
            steeringStrength = driftSteeringStrength;
            applyDriftVisual(horizontal, driftVisualSlideAmount);
        }
        else
        {
            steeringStrength = normalSteeringStrength;
            Quaternion moveRot = Quaternion.LookRotation(transform.forward, transform.up);

            VehicleMesh.rotation = Quaternion.Slerp(VehicleMesh.rotation, moveRot, Time.fixedDeltaTime * 5f);
        }
        steering(horizontal, steeringStrength, grip);
        rb.velocity -= gravity * transform.up * Time.fixedDeltaTime;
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

            // Apply force at suspension point in the up direction
            rb.AddForceAtPosition(suspensionPoint.up * force, suspensionPoint.position);

            lastLength = currentLength;
            Debug.Log(Vector3.Angle(hit.normal, suspensionPoint.up));
        }
        else
        {
            lastLength = restLength;
        }
    }

    void accelerate()
    {
        float speed = Vector3.Dot(rb.velocity, transform.forward);
        Vector3 accelForce = vertical * acceleration * transform.forward;
        if (Mathf.Abs(speed) > maxSpeed && vertical == lastInput)
        {
            accelForce *= 0.001f;
        }
        lastInput = vertical;
        if (Mathf.Abs(vertical) > 0.01f)
        {
            Debug.Log("adding force, theres input");
            Debug.DrawRay(transform.position, 1000f * accelForce, Color.red);
            rb.velocity += accelForce * Time.fixedDeltaTime;
            //rb.AddForceAtPosition(accelForce, suspensionPoint.position);
        }
        else 
        {
            if (Mathf.Abs(speed) > 0.1f) 
            {
                Vector3 decelForce = -transform.forward * deceleration * Mathf.Sign(speed);
                //rb.AddForceAtPosition(decelForce, suspensionPoint.position);
                rb.velocity += decelForce * Time.fixedDeltaTime;
                Debug.Log("Deceling");
            }
            else
            {
                // Stop residual drift
                Vector3 vel = rb.velocity;
                vel = transform.InverseTransformVector(vel); // local space
                vel.z = 0; // kill forward velocity
                rb.velocity = transform.TransformVector(vel);
            }
        }

        if (Input.GetKey(KeyCode.LeftShift))
        {
            Vector3 vel = rb.velocity;
            vel = transform.InverseTransformVector(vel); // local space
            vel.z = 0; // kill forward velocity
            rb.velocity = Vector3.Lerp(rb.velocity, transform.TransformVector(vel), breakAmount * Time.fixedDeltaTime);
            
        }
        //Debug.Log("speed: " + speed + " - rb.velocity: " + rb.velocity + " - transform.InverseTransformVector(rb.velocity): " + transform.InverseTransformVector(rb.velocity) + " - accelForce:" + accelForce);
    }

    void steering(float steerInput, float steerStrength, float grip)
    {
        if (Mathf.Abs(steerInput) > 0.01f)
        {
            currentSteer = Mathf.MoveTowards(
                currentSteer,
                steerInput,
                steerAcceleration * Time.fixedDeltaTime
            );
        }
        else
        {
            currentSteer = Mathf.MoveTowards(
                currentSteer,
                0,
                steerDeceleration * Time.fixedDeltaTime
            );
        }
        // Rotate car visually
        Quaternion turnRot = Quaternion.Euler(0, currentSteer * steerStrength * Time.fixedDeltaTime, 0);
        transform.rotation = transform.rotation * turnRot;

        // Correct velocity sideways (fake grip)
        Vector3 localVel = transform.InverseTransformDirection(rb.velocity);
        localVel.x *= grip; // < 1.0 means sliding, =0 kills all sideways drift
        rb.velocity = transform.TransformDirection(localVel);
    }

    void applyDriftVisual(float steerInput, float driftAmount)
    {
        Quaternion finalRot = Quaternion.Euler(0, steerInput * driftVisualSlideAmount, 0);

        VehicleMesh.localRotation = Quaternion.Slerp(VehicleMesh.localRotation, finalRot, Time.fixedDeltaTime * 5f);
    }
}
