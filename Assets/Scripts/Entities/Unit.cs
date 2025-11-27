using UnityEngine;


public class Unit : SelectableEntity
{
    public enum State : int
    {
        Idle = 0,
        Wander = 1,
        Seek = 2,
        Flee = 3,
        Arrive = 4
    }
    
    private Movement m_movement;
    private State m_currentState = State.Idle;
    
    
    public State CurrentState
    {
        get => m_currentState;
        set => m_currentState = value;
    }

    
    
    protected override void Awake()
    {
        base.Awake();
        m_movement = GetComponent<Movement>();
	}

    
    
    public void SetTargetPos(Vector3 pos)
    {
        m_movement.TargetPos = pos;
    }
    
    
    public void SetMovementSpeed(float speed)
    {
        m_movement.MaxSpeed = speed;
    }
    
    
    public void SetAngularSpeed(float angularSpeed)
    {
        m_movement.AngularSpeed = angularSpeed;
    }
}
