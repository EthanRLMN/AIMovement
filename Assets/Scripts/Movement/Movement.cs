using UnityEngine;
using Vector3 = UnityEngine.Vector3;

public class Movement : MonoBehaviour
{
    [SerializeField] private float MaxSpeed = 10f;
    [SerializeField] private float AngularSpeed = 180f;
    private Vector3 velocity = Vector3.zero;
    private float rotation = 0f;

    private float posOffsetY = 0.5f;
    private Vector3 targetPos;
    public Vector3 TargetPos
    {
        get => targetPos;
        set { targetPos = value; targetPos.y += posOffsetY; }
    }

    private void Start()
    {
        targetPos = transform.position;
    }

	public void Stop()
	{
		velocity = Vector3.zero;
	}

    protected float GetOrientationFromDirection(Vector3 direction)
    {
        if (direction.magnitude > 0.01f)
	        return Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg; // Returns the target angle

        return rotation;
    }

    // Update is called once per frame
    private void Update ()
    {
	    ComputeSteering();

		//      // keep position above the floor
		//RaycastHit hitInfo = new RaycastHit();
  //      if (Physics.Raycast(transform.position + Vector3.up * 10, Vector3.down, out hitInfo, 100, 1 << LayerMask.NameToLayer("Floor")))
  //      {
  //          transform.position = hitInfo.point + Vector3.up * posOffsetY;
  //      }
	}

    private void OnDrawGizmos()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawRay(transform.position, velocity);
	}


	private void ComputeSteering()
	{
		// Update position and rotation
		transform.position += velocity * Time.deltaTime;
		transform.eulerAngles = Vector3.up * rotation;
		
		Vector3 targetDir = (targetPos - transform.position);
		Vector3 steerVelocity = targetDir - velocity;
		    
		velocity += steerVelocity * Time.deltaTime;
		rotation += SteerRotation();
		
		// truncate to max speed
		if (velocity.magnitude > MaxSpeed)
		{
			velocity.Normalize();
			velocity *= MaxSpeed;
		}
	}


	private float SteerRotation()
	{
		float targetAngle = GetOrientationFromDirection(velocity);
		float deltaAngle = Mathf.DeltaAngle(rotation, targetAngle);
		
		float rotationSpeed = Mathf.Abs(deltaAngle) / 180.0f * AngularSpeed; // scale speed based on angle difference
		float smoothRotation = Mathf.Sign(deltaAngle) * Mathf.Min(rotationSpeed, Mathf.Abs(deltaAngle));

		return smoothRotation;
	}
}
