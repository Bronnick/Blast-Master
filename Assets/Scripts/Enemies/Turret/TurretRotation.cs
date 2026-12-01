using Unity.VisualScripting;
using UnityEngine;

public class TurretRotation : MonoBehaviour
{

    [SerializeField] float maxDetectionDistance = 15f;

    [SerializeField] float maxAngle = 90f;
    [SerializeField] float rotationSpeed = 45f;
    [SerializeField] float aimThreshold = 1f;
    
    GameObject player;

    Vector3 initialForward;
    Vector3 initialUp;
    Vector3 initialRight;
    Vector3 initialEulerAngles;
    Vector3 lastKnownPlayerPosition;
    bool hasTarget = false;

    void Start()
    {
        Debug.Log("Rotate started");
        player = FindAnyObjectByType<PlayerHealth>().gameObject;

        initialForward = transform.forward;
        initialUp = transform.up;
        initialRight = transform.right;
        initialEulerAngles = transform.eulerAngles;
    }

    // Update is called once per frame
    void Update()
    {
        
        if(!player.IsDestroyed()) {
            if (IsPlayerDetectable())
            {
                lastKnownPlayerPosition = player.transform.position; // обновляем, пока игрок в зоне
                hasTarget = true;
            }

            if (hasTarget)
            {
                RotateTowardsTarget(lastKnownPlayerPosition);
            }
        }
    }

    bool IsPlayerDetectable()
    {
        Vector3 toPlayer = player.transform.position - transform.position;
        
        if (toPlayer.magnitude > maxDetectionDistance) return false;

        float angleToPlayer = Vector3.Angle(initialForward, toPlayer.normalized);
        return angleToPlayer <= maxAngle;
    }

    void RotateTowardsTarget(Vector3 targetPosition)
    {
        Quaternion targetRotation = Quaternion.LookRotation(targetPosition - transform.position);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
    }


    public bool IsAimingAtPlayer()
    {
        if (player == null) return false;

        Vector3 toPlayer = (player.transform.position - transform.position).normalized;
        float angle = Vector3.Angle(transform.forward, toPlayer);

        return angle <= aimThreshold;
    }

    public bool IsPlayerInRange()
    {
        if (player == null) return false;

        float distance = Vector3.Distance(transform.position, player.transform.position);
        return distance <= maxDetectionDistance;
    }

    public bool CanHitPlayer()
    {
        return IsAimingAtPlayer() && IsPlayerInRange() && IsPlayerDetectable();
    }
}
