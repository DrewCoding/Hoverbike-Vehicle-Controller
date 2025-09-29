using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
    private Mover mover;
    float currentVerticalSpeed = 0f;
    bool isGrounded;
    public float movementSpeed = 7f;
    public float jumpSpeed = 10f;

    public float gravity = 10f;
    void Start()
    {
        //Get references;
        mover = GetComponent<Mover>();
    }

    void FixedUpdate()
    {
        //Run initial mover ground check;
        mover.CheckForGround();

        //Check whether the character is grounded and store result;
        isGrounded = mover.IsGrounded();

        Vector3 _velocity = Vector3.zero;

        //Add player movement to velocity;
        _velocity += transform.forward * Input.GetAxis("Vertical") * movementSpeed;

        _velocity += transform.right * Input.GetAxis("Horizontal") * movementSpeed;

        //Handle gravity;
        if (!isGrounded)
        {
            currentVerticalSpeed -= gravity * Time.fixedDeltaTime;
        }
        else
        {
            if (currentVerticalSpeed <= 0f)
                currentVerticalSpeed = 0f;
        }

        //Handle jumping;
        if (isGrounded && Input.GetKey(KeyCode.Space))
        {
            currentVerticalSpeed = jumpSpeed;
            isGrounded = false;
        }

        //Add vertical velocity;
        _velocity += transform.up * currentVerticalSpeed;
        mover.SetExtendSensorRange(isGrounded);
        mover.SetVelocity(_velocity);
    }
}
