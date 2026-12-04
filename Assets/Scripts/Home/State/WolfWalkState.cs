using UnityEngine;
using UnityEngine.UIElements;

public class WolfWalkState : BaseWolfState
{
    private float speed = 5f;

    public WolfWalkState(WolfHomeController wolf) : base(wolf) { }

    public override void EnterState()
    {
         wolf.animator.SetBool("isWalking", true);
    }

    public override void FixedUpdateState()
    {
        float move = wolf.GetMove();

        //Vector3 scale = wolf.transform.localScale;
        //if (move > 0) scale.x = Mathf.Abs(scale.x);
        //else if (move < 0) scale.x = -Mathf.Abs(scale.x);
        //wolf.transform.localScale = scale;

        wolf.rb.linearVelocity = new Vector2(move * speed, 0f);    
    }

    public override void EndState()
    {
        wolf.rb.linearVelocity = Vector2.zero;
        wolf.animator.SetBool("isWalking", false);
    }
}