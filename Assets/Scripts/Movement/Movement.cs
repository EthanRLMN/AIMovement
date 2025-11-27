using UnityEngine;
using Vector3 = UnityEngine.Vector3;


public class Movement : MonoBehaviour
{
    private float m_maxSpeed = 10f;
    private float m_angularSpeed = 180f; // degrees per second

    private readonly float m_posOffsetY = 0.5f;
    private float m_rotation = 0f;
    private Vector3 m_targetPos = Vector3.zero;
    private Vector3 m_velocity = Vector3.zero;

    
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
    }

    
    public void Stop()
    {
        m_velocity = Vector3.zero;
    }


    private float GetOrientationFromDirection(Vector3 direction)
    {
        if (direction.magnitude > Mathf.Epsilon)
            return Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg; // Returns the target angle

        return m_rotation;
    }


    private void ComputeSteering()
    {
        // Update position and rotation
        transform.position += m_velocity * Time.deltaTime;
        transform.eulerAngles = Vector3.up * m_rotation;

        Vector3 targetDir = m_targetPos - transform.position;
        Vector3 steerVelocity = targetDir - m_velocity;

        m_velocity += steerVelocity * Time.deltaTime;
        m_rotation += SteerRotation();

        // truncate to max speed
        if (!(m_velocity.magnitude > MaxSpeed))
            return;
        
        m_velocity.Normalize();
        m_velocity *= MaxSpeed;
    }


    private float SteerRotation()
    {
        float targetAngle = GetOrientationFromDirection(m_velocity);
        float deltaAngle = Mathf.DeltaAngle(m_rotation, targetAngle);

        float rotationSpeed = Mathf.Abs(deltaAngle) / 180.0f * m_angularSpeed; // scale speed based on angle difference
        float smoothRotation = Mathf.Sign(deltaAngle) * Mathf.Min(rotationSpeed, Mathf.Abs(deltaAngle));

        return smoothRotation;
    }
}