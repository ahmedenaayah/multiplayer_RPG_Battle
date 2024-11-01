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
          if(throwAttack)throwAttack.effectLaunchPosition = this;
        }
        else if(positionType == PositionType.Hit)
        {
            if (throwAttack) throwAttack.effectHitPosition = this;
        }
    }  
}
