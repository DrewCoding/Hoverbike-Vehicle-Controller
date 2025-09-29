using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnTowards : MonoBehaviour
{
    public float turnSpeed = 500f;

    Transform tr;
    Transform parentTransform;
    float currentYRotation = 0f;

    float currentZRotation = 0f;
    float newZRotation = 0f;

    float fallOffAngle = 90f;
    float initialInputAngleDiff = 0f;
    float tiltTime = 10f;

    SpeederController controller;

    bool initiatedInput = false;
    // Start is called before the first frame update
    void Start()
    {
        tr = transform;
        parentTransform = tr.parent;
        controller = GetComponentInParent<SpeederController>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Debug.DrawRay(transform.position, controller.getMovementDirection(), Color.magenta);
        steering(controller.getMovementDirection());
    }

    void steering(Vector3 _vector)
    {
        _vector = Vector3.ProjectOnPlane(_vector, parentTransform.up);

        float _magnitudeThreshold = 0.001f;

        //Normalize velocity direction;
        _vector.Normalize();

        Vector3 _currentForward = tr.forward;

        float _angleDifference = VectorMath.GetAngle(_currentForward, _vector, parentTransform.up);

        float _factor = Mathf.InverseLerp(0f, fallOffAngle, Mathf.Abs(_angleDifference));

        float _step = Mathf.Sign(_angleDifference) * _factor * Time.deltaTime * turnSpeed;

        if (_angleDifference < 0f && _step < _angleDifference)
            _step = _angleDifference;
        else if (_angleDifference > 0f && _step > _angleDifference)
            _step = _angleDifference;


        if (_vector.magnitude >= _magnitudeThreshold)
        {
            currentYRotation += _step;
            initialInputAngleDiff = Mathf.Abs(_angleDifference) <= 25 ? _angleDifference : 1.8f * _angleDifference;
            initialInputAngleDiff = Mathf.Clamp(initialInputAngleDiff, -180, 180);
            initiatedInput = true;

        }
        else
        {
            initiatedInput = false;
            initialInputAngleDiff = 0f;
        }

        if (currentYRotation > 360f)
            currentYRotation -= 360f;
        if (currentYRotation < -360f)
            currentYRotation += 360f;

        if (_step > 1f)
        {
            newZRotation = -90f * (Mathf.Abs(initialInputAngleDiff) / 180);
            tiltTime = 10f;
        }
        else if (_step < -1f)
        {
            newZRotation = 90f * (Mathf.Abs(initialInputAngleDiff) / 180);
            tiltTime = 10f;
        }
        else
        {
            newZRotation = 0;
            tiltTime = 5f;

        }

        newZRotation = Mathf.Clamp(newZRotation, -45, 45);
        currentZRotation = Mathf.Lerp(currentZRotation, newZRotation, tiltTime * Time.fixedDeltaTime);

        tr.localRotation = Quaternion.Euler(0f, currentYRotation, currentZRotation);
    }

    public float getNewZRotation()
    {
        return newZRotation;
    }
}
