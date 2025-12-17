using UnityEngine;
using Vector3 = UnityEngine.Vector3;


public class Movement : MonoBehaviour
{
    [SerializeField] private float m_maxSpeed = 10f;
    [SerializeField] private float m_angularSpeed = 720f;
    [SerializeField] private float m_arrivalRadius = 3f;
    [SerializeField] private float m_stopDistace = 0.1f;
    [SerializeField] private float m_waypointRadius = 0.3f;
    [SerializeField] private float m_minSpeedNearTarget = 0.05f;
    [SerializeField] private float m_minDistanceForClamp = 0.3f;
    [SerializeField] private float m_velocitySmoothFactor = 12f;
    
    private float m_rotation = 0f;
    private readonly float m_posOffsetY = 0.5f;
    private Vector3 m_targetPos = Vector3.zero;
    private Vector3 m_velocity = Vector3.zero;

    private bool isStopped = false;
    private bool isFinalDestination = false;
    
    private System.Collections.Generic.List<Vector3> m_path = null; // Current path that the unit should follow (world positions in order)
    private int m_currentPathIndex = 0; // Index of the current waypoint in the path
    
    public Vector3 TargetPos
    {
        get => m_targetPos;
        set
        {
            m_targetPos = value;
            m_targetPos.y += m_posOffsetY;
        }
    }

    public float MaxSpeed
    {
        get => m_maxSpeed;
        set => m_maxSpeed = value;
    }
    
    public float AngularSpeed
    {
        get => m_angularSpeed;
        set => m_angularSpeed = value;
    }


    private void Start()
    {
        m_targetPos = transform.position;
        isFinalDestination = true;
    }

    
    private void Update()
    {
        if (m_path != null && m_path.Count > 0)
        {
            FollowPath();
        }
        else
        {
            isFinalDestination = true;
            ComputeSteering();
        }
    }

    
    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, m_velocity);
        Gizmos.color = Color.red;
        Gizmos.DrawRay(transform.position, m_targetPos - transform.position);
        Gizmos.color = Color.green;
        Gizmos.DrawRay(transform.position, (m_targetPos - transform.position) - m_velocity);
    }

    
    public void Stop()
    {
        m_velocity = Vector3.zero;
        isStopped = true;
    }

    public void SetPath(System.Collections.Generic.List<Vector3> path)
    {
        m_path = path != null ? new System.Collections.Generic.List<Vector3>(path) : null;
        m_currentPathIndex = 0;
        isStopped = false;

        if (m_path != null && m_path.Count > 0)
        {
            TargetPos = m_path[m_currentPathIndex];
            isFinalDestination = (m_path.Count == 1);
        }
        else
        {
            isFinalDestination = true;
        }
    }


    private void FollowPath()
    {
        if (m_path == null || m_path.Count == 0)
        {
            isFinalDestination = true;
            ComputeSteering();
            return;
        }

        TargetPos = m_path[m_currentPathIndex];
        isFinalDestination = (m_currentPathIndex >= m_path.Count - 1);
        ComputeSteering();

        Vector3 pos = transform.position;
        float distance = (TargetPos - pos).magnitude;

        float radiusToUse = isFinalDestination ? m_stopDistace : m_waypointRadius;

        if (distance <= radiusToUse)
        {
            m_currentPathIndex++;

            if (m_currentPathIndex >= m_path.Count)
            {
                m_path = null;
                m_currentPathIndex = 0;
                isFinalDestination = true;
            }
        }
    }


    private float GetOrientationFromDirection(Vector3 direction)
    {
        if (direction.magnitude > Mathf.Epsilon)
            return Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg; // Returns the target angle

        return m_rotation;
    }


    private void ComputeSteering()
    {
        if (isStopped)
            return;
        
        Vector3 pos = transform.position;
        Vector3 targetRange = m_targetPos - pos;
        float distance = targetRange.magnitude;

        if (isFinalDestination && distance < m_stopDistace)
        {
            Stop();
            return;
        }
        
        Vector3 targetDir = targetRange.sqrMagnitude > Mathf.Epsilon ? targetRange.normalized : Vector3.zero;
        Vector3 targetVelocity = targetDir * MaxSpeed;
        
        if (targetVelocity.magnitude > MaxSpeed)
        {
            targetVelocity = targetVelocity.normalized * MaxSpeed;
        }
        
        if (distance < m_arrivalRadius)
        {
            float rangeScale = distance / m_arrivalRadius;
            targetVelocity *= rangeScale;
        }

        if (isFinalDestination && distance < m_minDistanceForClamp)
        {
            float currentSpeed = targetVelocity.magnitude;
            if (currentSpeed > m_minSpeedNearTarget)
            {
                targetVelocity = targetDir * m_minSpeedNearTarget;
            }
        }
        
        float smooth = m_velocitySmoothFactor * Time.deltaTime;
        m_velocity = Vector3.Lerp(m_velocity, targetVelocity, smooth);
        transform.position += m_velocity * Time.deltaTime;
        
        ComputeRotation();
    }


    private void ComputeRotation()
    {
        if (m_velocity.sqrMagnitude < Mathf.Epsilon)
            return;
        
        Vector3 flatDir = new Vector3(m_velocity.x, 0f, m_velocity.z);
        if (flatDir.sqrMagnitude < Mathf.Epsilon)
            return;
        
        Quaternion targetRot = Quaternion.LookRotation(flatDir, Vector3.up);
        
        float maxStep = AngularSpeed * Time.deltaTime;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, maxStep);

        m_rotation = transform.eulerAngles.y;
    }
}

