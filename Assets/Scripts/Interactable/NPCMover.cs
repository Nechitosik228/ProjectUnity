using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class NPCMover : MonoBehaviour
{
    private Transform _target;
    private float _speed = 1f;
    public Vector3 _startPosition { get; private set; }
    private float _patrolRadius = 5f;
    private float _acceleration = 1f;
    [SerializeField] private NavMeshAgent _Agent;
    private Vector3 _targetPosition;
    public void moveTo()
    {
        if (_target != null && _Agent != null)
        {
            _Agent.SetDestination(_targetPosition);
        }
        else
        {
            _targetPosition = _startPosition;
            _Agent.SetDestination(_targetPosition);

        }
    }
    public bool IsTargetReached()
    {
        if (_Agent.remainingDistance <= _Agent.stoppingDistance && !_Agent.pathPending)
        {
            return true;
        }
        return false;
    }
    public void GetDestionationPoint(Transform cord)
    {
        _target = cord;
        if (_target == null)
        {
            return;
        }

        _targetPosition = _target.position;
    }
    public void Initialized(float f, float r, float a)
    {
        _speed = f;
        _patrolRadius = r;
        _acceleration = a;
        _startPosition = transform.position;
        _Agent.speed = _speed;
        _Agent.acceleration = _acceleration;
    }
}