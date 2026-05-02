using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ghost : MonoBehaviour
{
    // Animations for scattering
    Animator anim;

    // Identity
    string ghostName;

    // Reference variables
    public GameObject player;
    public GameObject scatterPoint;
    public GhostHome ghostHome;
    public GameManager gameManager;

    // Movement variables
    GameObject nextBlock;
    bool canMove;
    bool hasNextBlock = false;
    float speed;
    float initialSpeed = 2f;
    float scaredSpeed = 3f;
    float rayCastLength = 1f;

    private Vector3 targetPos;
    GhostTargetSelector targetSelector;
    GhostTurnResolver turnResolver;

    // Mode variables
    private bool isChasemode = true;
    private bool isScaredMode;
    private bool isReleasedFromHome;

    // initial settings.
    Vector3 initialPosition;
    Quaternion initialRotation;

    public LayerMask layerMask;

    // Start is called before the first frame update
    void Awake()
    {
        ghostName = transform.name;
        targetSelector = new GhostTargetSelector(ghostName, transform, player, scatterPoint, ghostHome, gameManager);
        turnResolver = new GhostTurnResolver(transform);
        anim = GetComponent<Animator>();
        if (anim == null) print("ERROR: missing animator");
        speed = initialSpeed;
        initialPosition = GetHomePosition();
        initialRotation = transform.rotation;
        transform.position = initialPosition;
        HoldAtHome();
    }

    public void Reset()
    {
        ResetToHome(true);
    }

    public void HoldAtHome()
    {
        ResetToHome(false);
    }

    public void ReleaseFromHome()
    {
        isReleasedFromHome = true;
    }

    void ResetToHome(bool releasedFromHome)
    {
        transform.position = initialPosition;
        transform.rotation = initialRotation;
        hasNextBlock = false;
        canMove = false;
        nextBlock = null;
        isReleasedFromHome = releasedFromHome;
        SetMode("normal", true);

    }
    // Update is called once per frame
    void Update()
    {
        if (gameManager != null && gameManager.IsRoundMovementPaused()) return;
        if (!isReleasedFromHome) return;

        GhostTarget ghostTarget = targetSelector.GetTarget(isChasemode, isScaredMode);
        targetPos = ghostTarget.Position;
        Debug.DrawLine(transform.position, targetPos, ghostTarget.DebugColor, 0.1f);

        UpdateMovement();
    }

    void UpdateMovement()
    {
        if (hasNextBlock == false)
        {
            nextBlock = GetForwardBlock();
            if (nextBlock == null)
            {
                MoveForward();
            }
            else
            {
                hasNextBlock = true;
                canMove = true;
            }
        }
        else
        {
            if (canMove)
            // MOVE
            {
                Move(nextBlock);
            }
            else
            // TURN
            {
                HandleRoatationsBasedOnPlayerPosition(nextBlock);

                hasNextBlock = false;
                canMove = false;
            }
        }


    }

    public void HandleRoatationsBasedOnPlayerPosition(GameObject nextBlock)
    {
        turnResolver.HandleRotationsBasedOnTarget(nextBlock, targetPos);
    }
    private void MoveForward()
    {
        transform.position += transform.forward * Time.deltaTime * speed;
    }

    private void Move(GameObject nextTile)
    {
        if (Mathf.Abs(Vector3.Distance(transform.position, nextTile.transform.position)) >= 0.001f)
        {
            float step = speed * Time.deltaTime;
            transform.position = Vector3.MoveTowards(
                transform.position,
                nextTile.transform.position,
                step);
        }
        else
        {
            canMove = false;

        }
    }
    GameObject GetForwardBlock()
    {
        RaycastHit hit;
        Vector3 offsetStart = transform.position + transform.up / 2;

        offsetStart = transform.position;

        Ray ray = new Ray(offsetStart, transform.forward);
        if (Physics.Raycast(ray, out hit, rayCastLength, layerMask))
        {
            return (hit.transform.gameObject);
        }
        return null;
    }
    public void ToggleGhostMode(string mode)
    {
        // DEPRECATED
        //if (mode == "scared")
        //{
        //    anim.SetBool("isChaseMode", false);
        //}
        //else
        //{
        //    anim.SetBool("isChaseMode", true);
        //}
        //isChasemode = !isChasemode;
    }
    public void SetMode(string animation, bool isChasing)
    {
        isChasemode = isChasing;
        isScaredMode = animation == "scared";
        if (animation == "scared")
        {
            anim.SetBool("isChaseMode", false);
            speed = scaredSpeed;
        }
        else
        {
            anim.SetBool("isChaseMode", true);
            speed = initialSpeed;
        }
    }

    Vector3 GetHomePosition()
    {
        if (ghostHome != null)
        {
            return ghostHome.transform.position;
        }

        return transform.position;
    }

    private void OnDrawGizmos()
    {
        Vector3 offsetStart = transform.position + transform.up / 2;
        Gizmos.DrawRay(offsetStart, transform.forward);
    }
}

struct GhostTarget
{
    public Vector3 Position;
    public Color DebugColor;

    public GhostTarget(Vector3 position, Color debugColor)
    {
        Position = position;
        DebugColor = debugColor;
    }
}

class GhostTargetSelector
{
    const float ClydeScatterDistance = 8f;

    readonly string ghostName;
    readonly Transform ghostTransform;
    readonly GameObject player;
    readonly GameObject scatterPoint;
    readonly GhostHome ghostHome;
    readonly GameManager gameManager;
    bool missingGhostHomeWarningShown;

    public GhostTargetSelector(
        string ghostName,
        Transform ghostTransform,
        GameObject player,
        GameObject scatterPoint,
        GhostHome ghostHome,
        GameManager gameManager)
    {
        this.ghostName = ghostName;
        this.ghostTransform = ghostTransform;
        this.player = player;
        this.scatterPoint = scatterPoint;
        this.ghostHome = ghostHome;
        this.gameManager = gameManager;
    }

    public GhostTarget GetTarget(bool isChaseMode, bool isScaredMode)
    {
        if (isScaredMode)
        {
            return GetScaredTarget();
        }

        if (!isChaseMode)
        {
            return new GhostTarget(scatterPoint.transform.position, Color.red);
        }

        switch (ghostName)
        {
            case "Pinky":
                return GetPinkyTarget();
            case "Blinky":
                return new GhostTarget(player.transform.position, Color.red);
            case "Inky":
                return GetInkyTarget();
            case "Clyde":
                return GetClydeTarget();
            default:
                Debug.LogWarning("Unknown ghost target selector: " + ghostName);
                return new GhostTarget(player.transform.position, Color.white);
        }
    }

    GhostTarget GetPinkyTarget()
    {
        Vector3 targetPos;
        if (!gameManager.TryGetPinkyTarget(out targetPos))
        {
            targetPos = player.transform.position;
        }

        return new GhostTarget(targetPos, Color.magenta);
    }

    GhostTarget GetInkyTarget()
    {
        Vector3 targetPos;
        if (!gameManager.TryGetInkyTarget(out targetPos))
        {
            targetPos = player.transform.position;
        }

        return new GhostTarget(targetPos, Color.cyan);
    }

    GhostTarget GetClydeTarget()
    {
        float distanceToPlayer = Vector3.Distance(
            ghostTransform.position,
            player.transform.position);

        if (Mathf.Abs(distanceToPlayer) <= ClydeScatterDistance)
        {
            return new GhostTarget(scatterPoint.transform.position, Color.yellow);
        }

        return new GhostTarget(player.transform.position, Color.yellow);
    }

    GhostTarget GetScaredTarget()
    {
        if (ghostHome != null)
        {
            return new GhostTarget(ghostHome.transform.position, Color.red);
        }

        if (!missingGhostHomeWarningShown)
        {
            Debug.LogWarning("GhostHome is not assigned for " + ghostName + ". Falling back to scatter point.");
            missingGhostHomeWarningShown = true;
        }

        return new GhostTarget(scatterPoint.transform.position, Color.red);
    }
}
enum GhostBlockType
{
    none,
    upRight,
    upLeft,
    downRight,
    downLeft,
    leftUpDown,
    rightUpDown,
    leftRightDown,
    leftRightUp,
    cross,
    reverse,
    leftRight
}

class GhostTurnResolver
{
    readonly Transform transform;
    readonly Quaternion upDirection = Quaternion.Euler(0, 0, 0);
    readonly Quaternion downDirection = Quaternion.Euler(0, -180, 0);
    readonly Quaternion leftDirection = Quaternion.Euler(0, -90, 0);
    readonly Quaternion rightDirection = Quaternion.Euler(0, 90, 0);

    public GhostTurnResolver(Transform transform)
    {
        this.transform = transform;
    }
    public void HandleRotationsBasedOnTarget(GameObject nextBlock, Vector3 targetPos)
    {
        // Rotates gameobject based on
        GhostBlockType nextGhostBlockType = GetNextBlockType(nextBlock);

        // LEFT RIGHT ONLY
        if (nextGhostBlockType == GhostBlockType.leftRight)
        {
            //print("Coming right");
            // Get next block in a direction
            float tile1DistToTarget = Vector3.Distance(GetLeftBlockPos(), targetPos);
            float tile2DistToTarget = Vector3.Distance(GetRightBlockPos(), targetPos);

            if (tile1DistToTarget < tile2DistToTarget)
            {
                transform.eulerAngles = leftDirection.eulerAngles;
            }
            else
            {
                transform.eulerAngles = rightDirection.eulerAngles;
            }
        }

        // REVERSE BLOCK
        if (nextGhostBlockType ==GhostBlockType.reverse)
        {
            if (transform.eulerAngles == leftDirection.eulerAngles)
            {
                transform.eulerAngles = rightDirection.eulerAngles;
            }
            else if (transform.eulerAngles == rightDirection.eulerAngles)
            {
                transform.eulerAngles = leftDirection.eulerAngles;
            }
        }

        // STANDARD BLOCKS
        if (nextGhostBlockType == GhostBlockType.upRight)
        {
            if (transform.eulerAngles == leftDirection.eulerAngles)
            {
                transform.eulerAngles = upDirection.eulerAngles;
            }
            else if (transform.eulerAngles == downDirection.eulerAngles)
            {
                transform.eulerAngles = rightDirection.eulerAngles;
            }
        }

        if (nextGhostBlockType == GhostBlockType.upLeft)
        {
            if (transform.eulerAngles == rightDirection.eulerAngles)
            {
                transform.eulerAngles = upDirection.eulerAngles;
            }
            else if (transform.eulerAngles == downDirection.eulerAngles)
            {
                transform.eulerAngles = leftDirection.eulerAngles;
            }
        }

        if (nextGhostBlockType == GhostBlockType.downLeft)
        {

            if (transform.eulerAngles == rightDirection.eulerAngles)
            {
                transform.eulerAngles = downDirection.eulerAngles;
            }
            if (transform.eulerAngles == upDirection.eulerAngles)
            {
                transform.eulerAngles = leftDirection.eulerAngles;
            }
        }

        if (nextGhostBlockType == GhostBlockType.downRight)
        {
            if (transform.eulerAngles == leftDirection.eulerAngles)
            {
                transform.eulerAngles = downDirection.eulerAngles;
            }
            if (transform.eulerAngles == upDirection.eulerAngles)
            {
                transform.eulerAngles = rightDirection.eulerAngles;
            }
        }

        // DECISION BLOCKs
        // ¦ done
        // ¦ done
        // - done
        // -  done
        // + done

        // DECISION BLOCK - LEFT UP DOWN ¦
        if (nextGhostBlockType == GhostBlockType.leftUpDown)
        {
            //print("GHOST - next block = " + nextBlock.tag);

            // COMING RIGHT ¦
            if (transform.eulerAngles == rightDirection.eulerAngles)
            {

                // Get neighbour blocks
                float tile1DistToTarget = Vector3.Distance(GetLeftBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetRightBlockPos(), targetPos);

                if (tile1DistToTarget < tile2DistToTarget)
                {
                    transform.eulerAngles = upDirection.eulerAngles;
                }
                else
                {
                    transform.eulerAngles = downDirection.eulerAngles;
                }
            }
            // COMING UP ¦
            else if (transform.eulerAngles == upDirection.eulerAngles)
            {
                // Get next block in a direction
                float forwardDistToTarget = Vector3.Distance(GetForwardBlockPos(), targetPos);
                float westDistToTarget = Vector3.Distance(GetLeftBlockPos(), targetPos);

                if (forwardDistToTarget < westDistToTarget)
                {
                    transform.eulerAngles = upDirection.eulerAngles;
                }
                else
                {
                    transform.eulerAngles = leftDirection.eulerAngles;
                }
            }
            // COMING DOWN ¦
            //else if (transform.eulerAngles == downDirection.eulerAngles)
            else if (transform.eulerAngles == downDirection.eulerAngles)
            {
                //print("Coming down    ");
                // Get next block in a direction
                float tile1DistToTarget = Vector3.Distance(GetForwardBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetRightBlockPos(), targetPos);

                if (tile1DistToTarget < tile2DistToTarget)
                {
                    transform.eulerAngles = downDirection.eulerAngles;
                }
                else
                {
                    transform.eulerAngles = leftDirection.eulerAngles;
                }
            }
        }

        // DECISION BLOCK - RIGHT LEFT DOWN -
        else if (nextGhostBlockType == GhostBlockType.leftRightDown)
        {
            // COMING RIGHT -
            if (transform.eulerAngles == rightDirection.eulerAngles)
            {

                // Get neighbour blocks
                float tile1DistToTarget = Vector3.Distance(GetForwardBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetRightBlockPos(), targetPos);

                if (tile1DistToTarget < tile2DistToTarget)
                {
                    transform.eulerAngles = rightDirection.eulerAngles;
                }
                else
                {
                    transform.eulerAngles = downDirection.eulerAngles;
                }
            }
            // COMING UP -
            else if (transform.eulerAngles == upDirection.eulerAngles)
            {
                // print("Coming up");
                // Get next block in a direction
                float tile1DistToTarget = Vector3.Distance(GetRightBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetLeftBlockPos(), targetPos);

                if (tile1DistToTarget < tile2DistToTarget)
                {
                    transform.eulerAngles = rightDirection.eulerAngles;
                }
                else
                {
                    transform.eulerAngles = leftDirection.eulerAngles;
                }
            }
            // COMING LEFT -
            else if (transform.eulerAngles == leftDirection.eulerAngles)
            {
                //print("Coming left");
                // Get next block in a direction
                float tile1DistToTarget = Vector3.Distance(GetForwardBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetLeftBlockPos(), targetPos);

                if (tile1DistToTarget < tile2DistToTarget)
                {
                    transform.eulerAngles = leftDirection.eulerAngles;
                }
                else
                {
                    transform.eulerAngles = downDirection.eulerAngles;
                }
            }
        }

        // DECISION BLOCK - RIGHT UP DOWN ¦
        else if (nextGhostBlockType == GhostBlockType.rightUpDown)
        {
            // Coming Up ¦
            if (transform.eulerAngles == upDirection.eulerAngles)
            {
                //print("Coming up");
                // Get next block in a direction
                float tile1DistToTarget = Vector3.Distance(GetRightBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetForwardBlockPos(), targetPos);

                if (tile1DistToTarget < tile2DistToTarget)
                {
                    transform.eulerAngles = rightDirection.eulerAngles;
                }
                else
                {
                    transform.eulerAngles = upDirection.eulerAngles;
                }
            }
            // Coming down ¦
            else if (transform.eulerAngles == downDirection.eulerAngles)
            {
                //print("Coming down");
                // Get next block in a direction
                float tile1DistToTarget = Vector3.Distance(GetLeftBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetForwardBlockPos(), targetPos);
                //print("Coming down");

                if (tile1DistToTarget < tile2DistToTarget)
                {
                    //print("Coming down");
                    transform.eulerAngles = rightDirection.eulerAngles;
                }
                else
                {
                    transform.eulerAngles = downDirection.eulerAngles;
                }
            }
            // Coming left ¦
            else if (transform.eulerAngles == leftDirection.eulerAngles)
            {
                // Get next block
                //print("Coming left");
                float tile1DistToTarget = Vector3.Distance(GetLeftBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetRightBlockPos(), targetPos);

                if (tile1DistToTarget < tile2DistToTarget)
                {
                    transform.eulerAngles = downDirection.eulerAngles;
                }
                else
                {
                    transform.eulerAngles = upDirection.eulerAngles;
                }
            }
        }

        // DECISION BLOCK - LEFT RIGHT UP -
        else if (nextGhostBlockType == GhostBlockType.leftRightUp)
        {
            // Coming down -
            if (transform.eulerAngles == downDirection.eulerAngles)
            {
                //print("Coming down");
                // Get next block in a direction
                float tile1DistToTarget = Vector3.Distance(GetLeftBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetRightBlockPos(), targetPos);

                if (tile1DistToTarget < tile2DistToTarget)
                {
                    transform.eulerAngles = rightDirection.eulerAngles;
                }
                else
                {
                    transform.eulerAngles = leftDirection.eulerAngles;
                }
            }
            // Coming down -
            else if (transform.eulerAngles == leftDirection.eulerAngles)
            {
                //print("Coming left");
                // Get next block in a direction
                float tile1DistToTarget = Vector3.Distance(GetRightBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetForwardBlockPos(), targetPos);

                if (tile1DistToTarget < tile2DistToTarget)
                {
                    transform.eulerAngles = upDirection.eulerAngles;
                }
                else
                {
                    transform.eulerAngles = leftDirection.eulerAngles;
                }
            }
            // Coming right -
            else if (transform.eulerAngles == rightDirection.eulerAngles)
            {
                //print("Coming right");
                // Get next block in a direction
                float tile1DistToTarget = Vector3.Distance(GetLeftBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetForwardBlockPos(), targetPos);

                if (tile1DistToTarget < tile2DistToTarget)
                {
                    transform.eulerAngles = upDirection.eulerAngles;
                }
                else
                {
                    transform.eulerAngles = rightDirection.eulerAngles;
                }
            }

        }

        // DECISION BLOCK - CROSS +
        else if (nextGhostBlockType == GhostBlockType.cross)
        {
            //print("=>>>>>> CROSS ");
            // Coming down +
            if (transform.eulerAngles == downDirection.eulerAngles)
            {

                // Get next block in a direction
                float tile1DistToTarget = Vector3.Distance(GetLeftBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetRightBlockPos(), targetPos);
                float tile3DistToTarget = Vector3.Distance(GetForwardBlockPos(), targetPos);

                float min = Mathf.Min(Mathf.Min(tile1DistToTarget, tile2DistToTarget), tile3DistToTarget);

                if (tile1DistToTarget == min)
                {
                    transform.eulerAngles = rightDirection.eulerAngles;
                }
                else if (tile2DistToTarget == min)
                {
                    transform.eulerAngles = leftDirection.eulerAngles;
                }
                else if (tile3DistToTarget == min)
                {
                    transform.eulerAngles = downDirection.eulerAngles;
                }
            }
            // Coming up +
            else if (transform.eulerAngles == upDirection.eulerAngles)
            {
                //print("Coming up");
                // Get next block in a direction
                float tile1DistToTarget = Vector3.Distance(GetRightBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetForwardBlockPos(), targetPos);
                float tile3DistToTarget = Vector3.Distance(GetLeftBlockPos(), targetPos);

                float min = Mathf.Min(Mathf.Min(tile1DistToTarget, tile2DistToTarget), tile3DistToTarget);

                if (tile1DistToTarget == min)
                {
                    transform.eulerAngles = rightDirection.eulerAngles;
                }
                else if (tile2DistToTarget == min)
                {
                    transform.eulerAngles = upDirection.eulerAngles;
                }
                else if (tile3DistToTarget == min)
                {
                    transform.eulerAngles = leftDirection.eulerAngles;
                }
            }
            // Coming left +
            else if (transform.eulerAngles == leftDirection.eulerAngles)
            {
                // print("Coming left");
                // Get next block in a direction
                float tile1DistToTarget = Vector3.Distance(GetRightBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetForwardBlockPos(), targetPos);
                float tile3DistToTarget = Vector3.Distance(GetLeftBlockPos(), targetPos);

                float min = Mathf.Min(Mathf.Min(tile1DistToTarget, tile2DistToTarget), tile3DistToTarget);

                if (tile1DistToTarget == min)
                {
                    transform.eulerAngles = upDirection.eulerAngles;
                }
                else if (tile2DistToTarget == min)
                {
                    transform.eulerAngles = leftDirection.eulerAngles;
                }
                else if (tile3DistToTarget == min)
                {
                    transform.eulerAngles = downDirection.eulerAngles;
                }
            }
            // Coming right +
            else if (transform.eulerAngles == rightDirection.eulerAngles)
            {
                //print("Coming right");
                // Get next block in a direction
                float tile1DistToTarget = Vector3.Distance(GetRightBlockPos(), targetPos);
                float tile2DistToTarget = Vector3.Distance(GetForwardBlockPos(), targetPos);
                float tile3DistToTarget = Vector3.Distance(GetLeftBlockPos(), targetPos);

                float min = Mathf.Min(Mathf.Min(tile1DistToTarget, tile2DistToTarget), tile3DistToTarget);

                if (tile1DistToTarget == min)
                {
                    transform.eulerAngles = downDirection.eulerAngles;
                }
                else if (tile2DistToTarget == min)
                {
                    transform.eulerAngles = rightDirection.eulerAngles;
                }
                else if (tile3DistToTarget == min)
                {
                    transform.eulerAngles = upDirection.eulerAngles;
                }
            }

        }
    }

    Vector3 GetForwardBlockPos()
    {
        Debug.DrawRay(transform.position, transform.forward, Color.yellow, 3f);
        return transform.position + transform.forward;
    }

    Vector3 GetLeftBlockPos()
    {
        Debug.DrawRay(transform.position, -transform.right, Color.cyan, 3f);
        return transform.position + -transform.right;
    }

    Vector3 GetRightBlockPos()
    {
        Debug.DrawRay(transform.position, transform.right, Color.red, 3f);
        return transform.position + transform.right;
    }

    GhostBlockType GetNextBlockType(GameObject tile)
    {
        //string blockName = tile.transform.name;
        string blockName = tile.transform.tag;

        switch (blockName)
        {
            // DECISION BLOCKS ///////////////////////////////////////
            case "LeftUpDown":
                return GhostBlockType.leftUpDown;

            case "RightUpDown":
                return GhostBlockType.rightUpDown;

            case "LeftRightDown":
                return GhostBlockType.leftRightDown;

            case "LeftRightUp":
                return GhostBlockType.leftRightUp;

            case "Cross":
                return GhostBlockType.cross;

            // DECISION BLOCKS ///////////////////////////////////////
            case "DownLeft":
                return GhostBlockType.downLeft;

            case "UpRight":
                return GhostBlockType.upRight;

            case "UpLeft":
                return GhostBlockType.upLeft;

            case "DownRight":
                return GhostBlockType.downRight;

            case "Reverse":
                return GhostBlockType.reverse;

            case "LeftRight":
                return GhostBlockType.leftRight;

            case "NA":
                return GhostBlockType.none;

            default:
                // print("ERROR GetTileType");
                return GhostBlockType.none;

        }

    }

}
