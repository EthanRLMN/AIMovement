using UnityEngine;
using Vector3 = UnityEngine.Vector3;


public class Movement : MonoBehaviour
{
    [SerializeField] private float m_maxSpeed = 10f;
    [SerializeField] private float m_angularSpeed = 360f; // degrees per second
    [SerializeField] private float m_arrivalRadius = 10f;
    [SerializeField] private float m_stopDistace = 0.1f;
    
    private float m_rotation = 0f;
    private readonly float m_posOffsetY = 0.5f;
    private Vector3 m_targetPos = Vector3.zero;
    private Vector3 m_velocity = Vector3.zero;

    private bool isStopped = false;
    private bool isFinalDestination = false;

    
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
    }

    
    private void Update()
    {
        ComputeSteering();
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
        return;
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
        
        if (distance < m_stopDistace)
            Stop();
        
        Vector3 targetDir = targetRange.normalized;
        Vector3 targetVelocity = targetDir * MaxSpeed;
        
        if (distance < m_arrivalRadius)
        {
            float rangeScale = distance / m_arrivalRadius;
            targetVelocity *= rangeScale;
        }
        
        m_velocity = Vector3.Lerp(m_velocity, targetVelocity, Time.deltaTime);
        transform.position += m_velocity * Time.deltaTime;
        
        ComputeRotation();
    }


    private void ComputeRotation()
    {
        if (m_velocity.sqrMagnitude < Mathf.Epsilon)
            return;
        
        float targetAngle = GetOrientationFromDirection(m_velocity);
        float deltaAngle = Mathf.DeltaAngle(m_rotation, targetAngle);
        float rotationStep = Mathf.Sign(deltaAngle) * Mathf.Min(Mathf.Abs(deltaAngle), AngularSpeed * Time.deltaTime);
        
        m_rotation += rotationStep;
        transform.eulerAngles = Vector3.up * m_rotation;
    }
}