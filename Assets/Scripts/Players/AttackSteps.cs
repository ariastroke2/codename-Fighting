using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackSteps : MonoBehaviour
{
    [SerializeField] private PlayerActions _parentActions;

    public void AttackEnd()
    {
        _parentActions.AttackEnd();
    }

    public void HitboxStart()
    {
        _parentActions.HitboxStart();
    }

    public void HitboxEnd()
    {
        _parentActions.HitboxEnd();
    }


    public void FreezeUntilCondition(ConditionType condition)
    {
        _parentActions.MeetCondition(condition);
    }

    public void ApplySpeedVector()
    {
        _parentActions.ApplySpeedVector();  
    }

    public void SpeedModification2(Vector3 speed)
    {

    }

    public void SummonEffect(string name)
    {
        _parentActions.SummonEffect(name);
    }

    public void ListenNextAttack()
    {
        _parentActions.ListenNextAttack();
    }
}
