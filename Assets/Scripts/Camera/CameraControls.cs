using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CameraControls : MonoBehaviour
{
    // Start is called before the first frame update
    public string horizontalInputAxis = "Horizontal";
    public string verticalInputAxis = "Vertical";
    public Transform ObjCameraFollowObj;
    public Transform advancedWalkerController;
    public SpeederController speederController;
    float horizontalInput = 0f;
    float verticalInput = 0f;

    [SerializeField] float cameraFollowSpeed = 10f;
    [SerializeField] float inputSensitivity = 100f;
    [SerializeField] float coastingSensitivity = 5f;
    [SerializeField] float rotx = 0;
    [SerializeField] float roty = 0;
    [SerializeField] float xRotationTopClamp = 30f;
    [SerializeField] float xRotationBottomClamp = 30f;

    [SerializeField] float aimOffset = 0.5f;
    [SerializeField] float cameraReadjustTimer = 2f;
    float offset = 0f;
    [SerializeField] bool smoothFollow = true;
    bool autoHorizontalRotation = true;
    [SerializeField] LayerMask layerMask;
    [SerializeField] Transform cameraT;

    private Vector3 previousPosition;
    private Vector3 velocity;

    public Vector3 cameraDirectionToPlayer;
    public Transform characterBody;
    public KeyCode cameraOrigin = KeyCode.O;

    float _cameraReadjustTimer = 0;
    void Start()
    {
        if (advancedWalkerController != null)
        {
            previousPosition = advancedWalkerController.transform.position;
        }
        
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxisRaw(horizontalInputAxis);
        verticalInput = -Input.GetAxisRaw(verticalInputAxis);

        roty += (horizontalInput * inputSensitivity * Time.deltaTime);
        rotx += verticalInput * inputSensitivity * Time.deltaTime;
        
        if(roty > 360)
        {
            roty -= 360f;
        } else if(roty < 0)
        {
            roty += 360f;
        }
        
        rotx = Mathf.Clamp(rotx, -xRotationBottomClamp, xRotationTopClamp);

        //cameraDirectionToPlayer = Vector3.ProjectOnPlane(cameraT.forward, advancedWalkerController.transform.up).normalized;
        cameraDirectionToPlayer = CustomPhysics.ProjectOnPlane(cameraT.forward, advancedWalkerController.transform.up).normalized;

        //Debug.DrawRay(advancedWalkerController.transform.position, 5f * cameraDirectionToPlayer, Color.magenta);
        Debug.DrawRay(advancedWalkerController.transform.position, 5f * (CustomPhysics.ProjectOnPlane(cameraT.forward, advancedWalkerController.transform.up).normalized), Color.blue);

        Debug.DrawRay(advancedWalkerController.transform.position, aimOffset * cameraT.transform.right, Color.green);

        if (_cameraReadjustTimer >= cameraReadjustTimer)
        {
            //returnToOrigin(5f);
        }
    }

    void FixedUpdate()
    {
        Quaternion localRotation = Quaternion.Euler(rotx, roty, transform.rotation.z);
        transform.localRotation = ObjCameraFollowObj.rotation * localRotation;


        RaycastHit hit;
        if (Input.GetKey(KeyCode.Mouse1))
        {
            cameraFollowSpeed = 10f;
            if (Physics.SphereCast(advancedWalkerController.transform.position, 0.1f, cameraT.transform.right, out hit, aimOffset, layerMask))
            {
                offset = Mathf.Lerp(offset, hit.distance * 0.14f, 10f * Time.deltaTime);
            }
            else
            {
                offset = Mathf.Lerp(offset, aimOffset, 10f * Time.deltaTime);
            }

            transform.position = ObjCameraFollowObj.position + (cameraT.transform.right * offset * 0.7f);
        }

        if (Input.GetKey(cameraOrigin))
        {
            returnToOrigin(100);
        }

        if (!Input.GetKey(KeyCode.Mouse1))
        {
            offset = 0f;
            transform.position = Vector3.Lerp(transform.position, ObjCameraFollowObj.position, cameraFollowSpeed * Time.deltaTime);
        }

        if (advancedWalkerController != null)
        {
            velocity = (advancedWalkerController.transform.position - previousPosition) / Time.deltaTime;
            
            // Update the previous position for the next frame
            previousPosition = advancedWalkerController.transform.position;
        }

        if (horizontalInput <= 0.01 && verticalInput <= 0.01)
        {
            _cameraReadjustTimer += Time.deltaTime;
        }
        else
        {
            _cameraReadjustTimer = 0;
        }
    }

    public void cancelPreviousPosition()
    {
        previousPosition = advancedWalkerController.transform.position;
    }

    public void returnToOrigin(float time)
    {
        if (roty < 180)
        {
            roty = Mathf.Lerp(roty, 0f, Time.deltaTime * time);
        }
        else
        {
            roty = Mathf.Lerp(roty, 360f, Time.deltaTime * time);
        }
            rotx = Mathf.Lerp(rotx, 0f, Time.deltaTime * time);
    }

    public void setRotY(float i)
    {
        roty = i;
    }

    public void setRotX(float i)
    {
        rotx = i;
    }

    public void setAutoHorizontalRotation(bool i)
    {
        autoHorizontalRotation = i;
    }
}
