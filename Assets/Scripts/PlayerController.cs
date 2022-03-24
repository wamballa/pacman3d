using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;

public class PlayerController : MonoBehaviour
{
    // mouse look
    public float sensitivity = 2;
    public float smoothing = 1.5f;
    public Transform cameraTransform;

    Vector2 velocity;
    Vector2 frameVelocity;

    //bool canMove = true;
    //bool moveForward = false;
    //bool hitWall = false;
    //bool canTurn = true;
    //bool hasNextBlock = false;
    //bool canScan = true;
    //bool canRotate = true;
    bool iAmRotating = false;
    bool iAmMoving = false;

    public LayerMask layerMask;
    //public LayerMask blockMask;

    float rayCastLength = 1.2f;
    float rayBlockCheckLength = 20f;

    Vector3 targetPosition;
    Quaternion targetRotation;

    Rigidbody rb;

    GameObject nextBlock;

    float speed = 2f;
    float forwardMultiplier = 1f;

    // Rotations
    Quaternion upDirection = Quaternion.Euler(0, 0, 0);
    Quaternion downDirection = Quaternion.Euler(0, -180, 0);
    Quaternion leftDirection = Quaternion.Euler(0, -90, 0);
    Quaternion rightDirection = Quaternion.Euler(0, 90, 0);
    Quaternion angle;
    Quaternion currentRotation;
    float rotationSpeed = 50f;

    public PinkyForecastPosition pinkyForecastPosition;
    public Transform pinkyForecastMarker;
    public InkyForecastPosition inkyForecastPosition;
    public Transform inkyForecastMarker;

    public GameManager gameManager;

    private float startTime;
    private float journeyLength;
    private Vector3 startPosition;

    void Start()
    {
        targetPosition = transform.position;
    }

    void Update()
    {
        HandleMovement();
        //HandleMouseLook();
        if (Input.GetKeyUp(KeyCode.B))
        {
            CheckIfCanTurnLeft();
        }
    }
    private void FixedUpdate()
    {
        MovePlayer();
        //RotateMe();
    }
    void HandleMovement()
    {
        bool forward = Input.GetAxisRaw("Vertical") > 0;
       
        if (forward)
        {

            if (!iAmMoving)
            {
                //if (!iAmRotating)
                //{
                if (CheckIfCanGoForward())
                {
                    startTime = Time.time;
                    startPosition = transform.position;
                    targetPosition = transform.position + (transform.forward * forwardMultiplier);
                    journeyLength = Vector3.Distance(startPosition, targetPosition);
                    nextBlock = GetForwardBlock();
                    iAmMoving = true;
                }
                //}
            }
        }
    }

    void HandleMouseLook()
    {
        // Get smooth velocity.
        Vector2 mouseDelta = new Vector2(Input.GetAxisRaw("Mouse X"), 0);
        Vector2 rawFrameVelocity = Vector2.Scale(mouseDelta, Vector2.one * sensitivity);
        frameVelocity = Vector2.Lerp(frameVelocity, rawFrameVelocity, 1 / smoothing);
        velocity += frameVelocity;

        // Rotate camera left-right from velocity.
        cameraTransform.localRotation = Quaternion.AngleAxis(velocity.x, Vector3.up);
        //cameraTransform.rotation = Quaternion.AngleAxis(velocity.x, Vector3.up);
        Vector3 targetDir = transform.forward;
        Vector3 forward = cameraTransform.forward;

        print("target dir " + targetDir);
        print("forward " + forward);


        float angle = Vector3.SignedAngle(targetDir, forward, Vector3.up);
        //print("Angle " + angle);
        if (!iAmMoving)
        {
            if (angle > 80f && angle < 100f)
            {
                if (CheckIfCanTurnRight())
                {
                    print("Turn Right");
                    Quaternion targetRotation = transform.rotation * rightDirection;
                    transform.eulerAngles = targetRotation.eulerAngles;
                }

            }
            else if (angle < -80f && angle > -100f)
            {
                if (CheckIfCanTurnLeft())
                {
                    print("Turn Left");
                    Quaternion targetRotation = transform.rotation * leftDirection;
                    transform.eulerAngles = targetRotation.eulerAngles;
                }

            }
        }
    }
    public bool isPlayerMoving()
    {
        return iAmMoving;
    }
    public bool CheckIfCanTurnLeft()
    {
        RaycastHit hit;
        Ray ray = new Ray(transform.position, -transform.right);
        Debug.DrawRay(transform.position, -transform.right * 10f, Color.white, 1f);
        if (Physics.Raycast(ray, out hit, 10f, layerMask))
        {
            print("hit = " + hit.transform.name);
            if (hit.transform.name == "Block")
            {
                print("Can turn left "+hit.transform.tag);
                return true;
            }
        }
        return false;
    }
    public bool CheckIfCanTurnRight()
    {
        RaycastHit hit;
        Ray ray = new Ray(transform.position, transform.right);
        Debug.DrawRay(transform.position, transform.right * 10f, Color.black, 2f);
        if (Physics.Raycast(ray, out hit, 10f, layerMask))
        {
            if (hit.transform.name == "Block")
            {
                //print("Can turn right");
                return true;
            }
        }
        return false;
    }
    bool CheckIfCanGoForward()
    {
        RaycastHit hit;
        Ray ray = new Ray(transform.position, transform.forward);
        Debug.DrawRay(transform.position, transform.forward * 10f, Color.red, 1f);
        if (Physics.Raycast(ray, out hit, 10f, layerMask))
        {
            if (hit.transform.name == "Block")
            {
                return true;
            }
        }
        return false;
    }
    //void RotateMe()
    //{
    //    if (iAmRotating)
    //    {
    //        //canRotate = false;
    //        transform.rotation = Quaternion.Lerp(
    //            transform.rotation,
    //            targetRotation,
    //            rotationSpeed * Time.deltaTime);

    //        float a = Quaternion.Angle(transform.rotation, targetRotation);
    //        bool sameRotation = a == 0;

    //        if (sameRotation)
    //        {
    //            //print("Roation done "+transform.eulerAngles);
    //            Vector3 temp1 = transform.eulerAngles;
    //            temp1.y = Mathf.Ceil(temp1.y);
    //            transform.eulerAngles = temp1;
    //            transform.rotation = targetRotation;
    //            //print("Roation done - round up " + transform.eulerAngles);
    //            //print("rotation complete");
    //            iAmRotating = false;
    //            //canMove = true;
    //            //print("rotation complete "+transform.eulerAngles+ " "+ targetRotation.eulerAngles);
    //        }

    //    }
    //}

    private void LateUpdate()
    {
        float height = transform.position.y;
        Vector3 newPos = transform.position;
        newPos.y = height;
        cameraTransform.position = newPos;
    }
    void ForecastPositions()
    {
        if (true)
        {
            //Pinky
            pinkyForecastMarker.position = transform.position;
            pinkyForecastMarker.rotation = transform.rotation;
            gameManager.SetPinkyTarget(pinkyForecastPosition.GetPinkyTargetBlock(nextBlock));
            //Inky
            inkyForecastMarker.position = transform.position;
            inkyForecastMarker.rotation = transform.rotation;
            gameManager.SetInkyTarget(inkyForecastPosition.GetInkyTargetBlock(nextBlock));
        }
    }
    void MovePlayer()
    {
        if (iAmMoving)
        {
            float distCovered = (Time.time - startTime) * speed;
            float fractionOfJourney = distCovered / journeyLength;
            transform.position = Vector3.Lerp(startPosition, targetPosition, fractionOfJourney);
            float d = Mathf.Abs(Vector3.Distance(transform.position, targetPosition));
            //print(d);
            if (d == 0)
            {
                //print("STOP moving forward " + transform.position);
                ForecastPositions();
                iAmMoving = false;
            }
        }
    }
    GameObject GetForwardBlock()
    {
        RaycastHit hit;
        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out hit, 1))
        {
            if (hit.transform.name == "Block")
                return (hit.transform.gameObject);
        }
        return null;
    }






    //private void MoveTowards(GameObject nextBlock)
    //{
    //    float d = Mathf.Abs(Vector3.Distance(transform.position, nextBlock.transform.position));
    //    if (d >= 0.001f)
    //    {
    //        //canTurn = false;
    //        //canScan = false;
    //        float step = speed * Time.deltaTime;
    //        transform.position = Vector3.MoveTowards(
    //            transform.position,
    //            nextBlock.transform.position,
    //            step);
    //    }
    //    else
    //    {
    //        canMove = false;
    //    }


    //if (d <= 0.1f )
    //{
    //    print("Can scan " + d);
    //    canTurn = true;
    //    canScan = true;
    //}
    //}
    //void GetNextBlock()
    //{
    //    if (true)
    //    {
    //        RaycastHit hit;
    //        Ray ray = new Ray(transform.position, transform.forward);

    //        if (Physics.Raycast(ray, out hit, rayBlockCheckLength, blockMask))
    //        {
    //            //print("hit block " + hit.transform.gameObject.tag);
    //            if (hit.transform.name == "Block")
    //            {
    //                nextBlock = hit.transform.gameObject;
    //            }
    //            else
    //            {
    //                //nextBlock = null;
    //            }
    //        }
    //    }
    //}
    //void CheckForwardForWalls()
    //{
    //    //if (!hitWall)
    //    //{
    //    RaycastHit hit;
    //    Ray ray = new Ray(transform.position, transform.forward);
    //    if (Physics.Raycast(ray, out hit, rayCastLength, layerMask))
    //    {
    //        print("hit wall");
    //        //rb.velocity = Vector3.zero;
    //        hitWall = true;
    //        moveForward = false;
    //        //canInput = true;
    //    }
    //    else
    //    {
    //        //hitWall = false;
    //    }
    //    //}

    //}
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.magenta;
        //Gizmos.DrawRay(transform.position, transform.forward * 2);
        Vector3 newPos = transform.position + transform.forward;
        Gizmos.DrawWireSphere(newPos, 0.5f);
    }
}
