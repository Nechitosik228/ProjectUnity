using UnityEngine;

public class NPC : NPCBase
{
    protected override void OnTickAi(float deltaTime)
    {
        switch (_CurrentState)
        {
            case AIState.Idle:
                break;
            case AIState.Patrol:
                break;
            case AIState.Chase:
                break;
            case AIState.Attack:
                break;
            default:
                break;
        }
    }
    protected override void OnTickAnim(float deltaTime)
    {

    }
    protected override void OnTickPhisycs(float deltaTime)
    {

    }

}