using UnityEngine;

public class Enity_AnimationEvents : MonoBehaviour
{
    private Enity enity;

    private void Awake()
    {
        enity = GetComponentInParent<Enity>();
    }
    
    public void DamageTarget()
    {
        enity.DamageTargets();
        Debug.Log("DamageTarget called from animation event");
    }

    public void DisableMovementAndJump()
    { 
        enity.SetCanMoveAndJump(false);
    }

    public void EnableMovementAndJump()
    {
        enity.SetCanMoveAndJump(true);
    }


}
