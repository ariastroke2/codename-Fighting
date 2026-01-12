using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct AttackMessage
{
    public int Damage;
    public float Knockback;
    public Vector2 ForceDirection;
    public int AttackingTeam;

    public AttackMessage(int damage, float knockback, Vector2 direction, int attackingTeam)
    {
        Damage = damage;
        Knockback = knockback;
        ForceDirection = direction;
        AttackingTeam = attackingTeam;
    }
}
