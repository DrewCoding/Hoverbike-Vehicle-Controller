using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraCollider : MonoBehaviour
{
    [SerializeField] float rayThickness = 0.4f;
    [SerializeField] float maxDistance = 11f;
    [SerializeField] float minDistance = 1f;
    [SerializeField] Transform character;
    Vector3 dollyDir;
    [SerializeField] float distance;
    [SerializeField] LayerMask layerMask;
    // Start is called before the first frame update
    void Awake()
    {
        dollyDir = transform.localPosition.normalized;
        distance = transform.localPosition.magnitude;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Vector3 desireCameraPos = transform.parent.TransformDirection(maxDistance * dollyDir);
        Debug.DrawRay(transform.parent.position + (0.4f * transform.parent.forward), desireCameraPos, Color.red);
        RaycastHit hit;

        if (Input.GetKey(KeyCode.Mouse1))
        {
            maxDistance = Mathf.Lerp(maxDistance, 7f, 10f * Time.deltaTime);
        }
        else
        {
            maxDistance = Mathf.Lerp(maxDistance, 8f, 10f * Time.deltaTime);
        }

        if(Physics.SphereCast(transform.parent.position + (0.4f * transform.parent.forward), rayThickness, desireCameraPos, out hit, maxDistance, layerMask))
        {
            distance = Mathf.Clamp(hit.distance * 0.9f, minDistance, maxDistance);
        }
        else
        {
            distance = maxDistance;
        }
        transform.localPosition = Vector3.Lerp(transform.localPosition, dollyDir * distance, 45f * Time.deltaTime);
        //transform.localPosition = dollyDir * distance;
    }
}
