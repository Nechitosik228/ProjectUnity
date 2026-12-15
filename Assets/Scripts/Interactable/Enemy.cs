using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class Enemy : NPCBase
{

    protected override void OnTickAi(float deltaTime)
    {
        FindPlayer();

        switch (_CurrentState)
        {
            case AIState.Idle:
                FindPointOfInterest();
                break;
            case AIState.IdleAnimation:
                PlayAnimation();
                break;
            case AIState.Patrol:
                CheckPatrol();
                break;
            case AIState.Chase:
                break;
            case AIState.Attack:
                break;
            default:
                break;
        }

    }

    private void CheckPatrol()
    {
        if (!ONCheckNumberOfPoint())
        {
            ChangeState(AIState.Idle);
            return;
        }
        if (_Mover.IsTargetReached())
        {
            _moveX = 1f;
            float rdchance = Random.Range(0, 1f);
            if (rdchance <= _idleChance)
            {
                ChangeState(AIState.IdleAnimation);
                return;
            }
            Debug.Log("hahaha");
            if (_currentPointIndex != -1)
            {
                _points.RemoveAt(_currentPointIndex);
            }
            if (!ONCheckNumberOfPoint()) return;
            _currentPointIndex = Random.Range(0, _points.Count);
            _Mover.GetDestionationPoint(_points[_currentPointIndex].transform);
        }

    }

    private void PlayAnimation()
    {
        _moveX = 0f;
        if (Timer() == true)
        {
            ChangeState(AIState.Idle);
        }
    }

    private void UpdateAnimation()
    {
        _Animator.RunAnimationNPC(_moveX);
    }

    private void FindPointOfInterest()
    {
        Collider[] collider = Physics.OverlapSphere(_Mover._startPosition, _lifeRadius);
        foreach (Collider col in collider)
        {
            if (col.gameObject.TryGetComponent<PatrolPoint>(out PatrolPoint point))
            {
                _points.Add(point);
            }
        }

        if (ONCheckNumberOfPoint())
        {
            ChangeState(AIState.Patrol);
        }
    }
    private bool ONCheckNumberOfPoint()
    {
        return _points.Count > 0;

    }
    protected override void OnTickAnim(float deltaTime)
    {
        UpdateAnimation();
    }
    protected override void OnTickPhisycs(float deltaTime)
    {
        _Mover.moveTo();
    }
    private void FindPlayer()
    {
        Collider[] Kit = Physics.OverlapSphere(transform.position, _sightRadius);
        foreach (Collider col in Kit)
        {
            if (col.gameObject.TryGetComponent<MyPlayerController>(out MyPlayerController cont))
            {
                _Mover.GetDestionationPoint(cont.transform);
                ChangeState(AIState.Chase);
            }
        }
    }
}