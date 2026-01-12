using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// unityeditor oninspectprgui

[CreateAssetMenu(menuName = "Character/Attack", fileName = "NewAttack")]
public class Attack : ScriptableObject
{
    [Header("Attack Class Type")]
    public string AttackClassType;

    [Header("Attack properties")]
    public CastableHitbox Hitbox;

    public bool DisableFriction;
    public bool DisableInput;
    public bool ResetSpeed;
    public bool DisableMovement;

    [Header("Attack duration")]
    public AnimationClip AssociatedAnimation;

    [Header("Attack impulse")]
    public SpeedType SpeedType;
    public Vector3 ImpulseVector;

    [Header("Attack effects")]
    public CastableObject[] Effects;

    [Header("Sequence")]
    public Attack Next;
}
