using System;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.AI;
//COPY!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
[RequireComponent(typeof(NavMeshAgent))]
public abstract class NPCBase : MonoBehaviour
{
    public NPCType _Type { get; private set; }
    public NPCName _Name { get; private set; }
    public AIState _CurrentState { get; protected set; }

    [SerializeField] protected NPCMover _Mover;
    [SerializeField] protected NPCAnimator _Animator;
    protected List<PatrolPoint> _points = new List<PatrolPoint>();
    protected int _currentPointIndex = -1;
    protected float _lifeRadius = 10f;
    protected float _sightRadius = 3f;
    protected float _idleChance = 0.25f;
    protected float _timer = 5f;
    protected float _lastPointTime = 0f;
    protected float _moveX = 0f;
    private void Start()
    {
        _Mover.Initialized(5f, _lifeRadius, 1f);
    }

    public bool Timer()
    {
        bool t = false;
        _lastPointTime += Time.deltaTime;
        if (_lastPointTime >= _timer)
        {
            t = true;
            _lastPointTime = 0f;
        }
        return t;
    }
    public virtual void Initialize(NPCStats stats)
    {
        _Type = stats.Type;
        _Name = stats.Name;
        _Mover.Initialized(stats.Speed, _lifeRadius, 1f);
    }
    protected void ChangeState(AIState aIstate)
    {
        if (_CurrentState == aIstate)
        {
            return;
        }
        _CurrentState = aIstate;
    }
    protected abstract void OnTickAi(float deltaTime);
    protected abstract void OnTickPhisycs(float deltaTime);
    protected abstract void OnTickAnim(float deltaTime);
    private void Update()
    {
        OnTickAi(Time.deltaTime);
    }
    private void FixedUpdate()
    {
        OnTickPhisycs(Time.fixedDeltaTime);
    }
    private void LateUpdate()
    {
        OnTickAnim(Time.deltaTime);
    }

}
public enum AIState
{
    Idle,
    Patrol,
    Chase,
    IdleAnimation,
    Attack
}