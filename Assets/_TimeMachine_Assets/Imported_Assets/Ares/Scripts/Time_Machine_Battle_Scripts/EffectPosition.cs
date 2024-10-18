using UnityEngine;

public class EffectPosition : MonoBehaviour
{
    public PositionType positionType;
    public enum PositionType
    {
        Hit,Launch
    }
    void Start()
    {
        var throwAttack = transform.GetComponentInParent<Ares.Examples.ThrowAttack>();
        if (positionType == PositionType.Launch)
        {
            throwAttack.effectLaunchPosition = this;
        }
        else if(positionType == PositionType.Hit)
        {
            throwAttack.effectHitPosition = this;
        }
    }  
}
