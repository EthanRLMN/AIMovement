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
    
    
    public State CurrentState { get => m_currentState; set => m_currentState = value; }
    public Vector3 FormationOffset { get; set; } = Vector3.zero;
    
    private Movement m_movement;
    private State m_currentState = State.Idle;
    
    
    
    protected override void Awake()
    {
        base.Awake();
        m_movement = GetComponent<Movement>();
	}


    private void Update()
    {
        UpdateStateMachine();
    }


    public void SetTargetPos(Vector3 pos)
    {
        m_movement.TargetPos = pos;
        SetState(State.Seek);
    }
    
    
    public void SetMovementSpeed(float speed)
    {
        m_movement.MaxSpeed = speed;
    }
    
    
    public void SetAngularSpeed(float angularSpeed)
    {
        m_movement.AngularSpeed = angularSpeed;
    }
    
    
    
    # region State Machine
    
    private void UpdateStateMachine()
    {
        switch (m_currentState)
        {
            case State.Idle:
                UpdateIdle();
                break;

            case State.Seek:
                UpdateSeek();
                break;

            case State.Arrive:
                UpdateArrive();
                break;
        }
        
        Debug.Log(m_currentState);
    }
    
    
    private void SetState(State newState)
    {
        m_currentState = newState;

        switch (newState)
        {
            case State.Idle:
                m_movement.Stop();
                break;
            
            case State.Seek:
                m_movement.MaxSpeed = 10f;
                break;
        }
    }
    
    
    private void UpdateIdle() {}


    private void UpdateSeek()
    {
        float distance = Vector3.Distance(transform.position, m_movement.TargetPos);
        if (distance < 2f)
            SetState(State.Arrive);
    }


    private void UpdateArrive()
    {
        float distance = Vector3.Distance(transform.position, m_movement.TargetPos);

        if (distance <= 0.2f)
        {
            m_movement.Stop();
            SetState(State.Idle);
            return;
        }
    }
    
    #endregion
}
