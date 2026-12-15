using UnityEngine;

public class NPCAnimator : MonoBehaviour
{
    [SerializeField] private Animator _anim;
    // private const string _speed = "Speed";
    private const string _moveX = "MoveX";
    // private const string _moveY = "MoveY";
    // private const string _idle = "Idle";

    public void RunAnimationNPC(float moveX)
    {
        _anim.SetFloat(_moveX, moveX);
    }
}
