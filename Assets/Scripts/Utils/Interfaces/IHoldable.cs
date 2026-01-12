using System;
using UnityEngine;

public interface IAttackHoldable
{
    void EndAttack() { }
    void EndCooldown();
    void ReleaseButton() { }
    void SetTarget(GameObject target) { }
    void SetOffset(Vector3 offset) { }
}
