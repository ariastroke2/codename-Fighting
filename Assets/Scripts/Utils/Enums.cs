public enum AttackStrengthType
{
    None,
    StrongAttack,
    LightAttack
}

public enum ConditionType
{
    UntilDurationExpires,
    UntilTouchingGround,
    UntilButtonRelease,
    UntilChargeRelease,
}

public enum AttackStatus
{
    None,
    Execute,
    Charge,
    Windup,
    Release,
    Cooldown,
    Sequence,
    ForcedSequence
}

public enum Direction
{
    None,
    Up,
    Down,
    Left,
    Right
}

public enum SpeedType
{
    Impulse,
    ConstantSpeed,
    SetSpeed,
    LowFriction
}

public enum StatusType
{
    Freeze,
    Stun,
    Drop,
}