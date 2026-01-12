using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerActions : MonoBehaviour, IDamageable
{
    [Header("Character Movement Attributes")]
    public int Team;
    public int Hp;

    [Header("Character Movement Attributes")]
    public float JumpForce = 0f;
    public float WallJumpForce = 0f;

    public float SprintSpeed = 1.5f;
    public float AirSpeed = 0.5f;
    public float BaseSpeed = 1f;

    [Header("Moveset")]
    public AttackCollection attackCollection;

    private bool _isTouchingGround;

    private bool isMovementEnabled;
    private bool isInputEnabled;
    private bool isDirectionEnabled;
    private bool isFrictionOn;



    // Player inputs
    private Dpad _Dpad;
    private bool _IsHoldingJump = false;
    private bool _IsHoldingSprint = false;

    private bool _IsFacingRight;

    // Player state
    private List<GameObject> _GroundChunks = new();
    private GameObject _LastWallChunk = null;

    // Attack execution variables
    private bool _attackButtonHeld;
    private float _attackCharge;
    private AttackStrengthType _attackStrengthType;
    private Attack _currentAttack;
    private AttackStatus _attackStatus;

    private CastableHitbox _castableHitbox = new();     // Hitbox to be casted when attack reaches climax
    private GameObject _hitboxObj;

    private float _conditionTimer;

    private CastableObject[] _pendingEffects; // Visual or technical effects to be casted
    private List<GameObject> _attackHeldObjects = new();    // Updates attack state for objects that persist, ex; lingering fire


    // Unity components
    private Rigidbody _Rigidbody;
    private BoxCollider _boxCollider;
    [SerializeField] private Animator _animator;
    private LayerMask _terrainMask;
    private Transform _modelTransform;


    #region Unity MonoBehavior calls
    void Start()
    {
        _Rigidbody = GetComponent<Rigidbody>();
        _boxCollider = GetComponent<BoxCollider>();
        _modelTransform = transform.Find("ModelTransform").transform;
        _animator.runtimeAnimatorController = attackCollection.animatorController;

        _terrainMask = LayerMask.NameToLayer("Terrain");
        _IsFacingRight = true;

        isMovementEnabled = true;
        isInputEnabled     = true;
        isDirectionEnabled = true;
        isFrictionOn = true;

        Entity.DisableCollision(_boxCollider);

        Camera.main.GetComponent<CameraFocuser>().target = transform;
    }

    void Update()
    {
        if (transform.position.y < -30f)
            Respawn();
        _isTouchingGround = (_GroundChunks.Count > 0); 
    }

    void Respawn()
    {
        Hp = 100;
        transform.position = Vector3.zero;
    }

    private void FixedUpdate()
    {
        ApplyMovement();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.layer == _terrainMask.value)
        {
            Vector3 DistanceAvg = Vector3.zero;
            foreach (ContactPoint point in collision.contacts)
            {
                DistanceAvg += point.normal;
            }
            DistanceAvg /= collision.contactCount;
            if (Mathf.Abs(DistanceAvg.y) > Mathf.Abs(DistanceAvg.x) && Mathf.Abs(DistanceAvg.y) > Mathf.Abs(DistanceAvg.z))
            {
                if (DistanceAvg.y > 0)
                    _GroundChunks.Add(collision.gameObject);
                else { /* ceiling */ }
            }
            else { 
                _LastWallChunk = collision.gameObject;
            }
        }
        else { /* non terrain collision */ }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.layer == 3)
        {
            if(_GroundChunks.Contains(collision.gameObject))
                _GroundChunks.Remove(collision.gameObject);
            if (_LastWallChunk == collision.gameObject)
                _LastWallChunk = null;
        }
    }

    #endregion

    #region Inputs

    public void AssignDpad(ref Dpad dpad)
    {
        _Dpad = dpad;
        // _Dpad.Subscribe(TriggerRight, Direction.Right);
    }

    void TriggerRight() { }

    public void TriggerJumpInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
        {
            _IsHoldingJump = true;
            ApplyJump();
        }
        if (ctx.canceled)
        {
            _IsHoldingJump = false;
        }
    }

    public void TriggerSprintInput(InputAction.CallbackContext ctx)
    {
        if (ctx.performed) { _IsHoldingSprint = true; }
        if (ctx.canceled) { _IsHoldingSprint = false; }
    }

    public void ExecuteInput(string inputName)
    {
        // Execute attack sequence
        if (_attackStatus == AttackStatus.Sequence)
        {
            _attackButtonHeld = true;
            _attackStatus = AttackStatus.Execute;
            _currentAttack = _currentAttack.Next;

            AttackStart();
            return;
        }
        // Execute isolated attack
        if (_attackStatus == AttackStatus.None)
        {
            _attackButtonHeld = true;
            _attackStatus = AttackStatus.Execute;
            _attackStrengthType = EnumAttack(inputName);
            AttackCommand();

            AttackStart();
        }
    }

    public void ReleaseInput(string inputName)
    {
        if (_attackStrengthType == EnumAttack(inputName))
        {
            _attackButtonHeld = false;
        }
    }

    #endregion

    #region Movement

    void ApplyJump()
    {
        if (isInputEnabled)
        {
            if (_isTouchingGround)
            {
                _Rigidbody.velocity += new Vector3(0, -_Rigidbody.velocity.y, 0);
                _Rigidbody.AddForce(new Vector3(0, JumpForce, 0), ForceMode.Impulse);
            }else if (_LastWallChunk != null)
            {
                float WallNormal = transform.position.x - _LastWallChunk.transform.position.x;
                WallNormal /= Mathf.Abs(WallNormal);

                _Rigidbody.velocity += new Vector3(0, -_Rigidbody.velocity.y, 0);
                _Rigidbody.AddForce(new Vector3(WallNormal * WallJumpForce, JumpForce, 0), ForceMode.Impulse);
            }
        }
    }

    void ApplyMovement()
    {
        if (isInputEnabled && isFrictionOn)
        {
            Vector3 newSpeed = new(_Dpad.Digitalized.x, 0f, _Dpad.Digitalized.y);   // movement vector
            if (isDirectionEnabled && _Dpad.Digitalized.x != 0)
                _IsFacingRight = (_Dpad.Digitalized.x > 0);

            if (_IsHoldingSprint)
                newSpeed.x *= SprintSpeed;
            else
                newSpeed *= BaseSpeed;
            
            // if (!_isTouchingGround)
            // {
            //     newSpeed *= AirSpeed;
            // }

            _Rigidbody.velocity += newSpeed;
        }

        if (isFrictionOn)
        {
            _Rigidbody.velocity = new Vector3(_Rigidbody.velocity.x * 0.8f, _Rigidbody.velocity.y, _Rigidbody.velocity.z * 0.8f);
        }

        _modelTransform.localScale = new Vector3(1, 1, (_IsFacingRight ? 1 : -1));

        Vector3 HorizontalVelocity = _Rigidbody.velocity;
        HorizontalVelocity.y = 0f;

        _animator.SetFloat("SpeedX", HorizontalVelocity.magnitude);
        _animator.SetFloat("SpeedY", _Rigidbody.velocity.y);
    }

    #endregion

    #region Attacks

    private void AttackStart()
    {
        Debug.Log("_currentAttack > " + _currentAttack);
        
        _attackCharge = 1f;

        isMovementEnabled = !_currentAttack.DisableMovement;
        if(_currentAttack.ResetSpeed)
            _Rigidbody.velocity = Vector3.zero;
        isFrictionOn = !_currentAttack.DisableFriction;
        isInputEnabled = !_currentAttack.DisableInput;

        _animator.SetTrigger(_currentAttack.AttackClassType);

        CastAttack(_currentAttack);
    }

    public void AttackEnd()
    {
        // Update AttackHoldables state
        foreach (GameObject item in _attackHeldObjects)
        {
            if (item != null)
                item.GetComponent<IAttackHoldable>()?.EndCooldown();
        }

        // Attack ended. Clear all
        _attackHeldObjects.Clear();
        _pendingEffects = null;

        isMovementEnabled = true;
        isDirectionEnabled = true;
        isFrictionOn = true;
        isInputEnabled = true;

        _attackStrengthType = AttackStrengthType.None;
        _attackStatus = AttackStatus.None;
        _animator.SetTrigger("BackToIdle");
    }

    public void HitboxStart()
    {
        CastHitbox(_castableHitbox);
    }

    public void HitboxEnd()
    {
        Destroy(_hitboxObj);
    }

    public void ApplySpeedVector()
    {
        Vector3 speed = _currentAttack.ImpulseVector;
        SpeedType type = _currentAttack.SpeedType;
        speed.x *= (_IsFacingRight ? 1 : -1);
        if (type == SpeedType.Impulse)
            _Rigidbody.AddForce(speed, ForceMode.VelocityChange);
        else if (type == SpeedType.SetSpeed)
            _Rigidbody.velocity = speed;
        else if (type == SpeedType.ConstantSpeed)
            _Rigidbody.velocity = speed;
    }

    public void SummonEffect(string name)
    {
        Debug.Log("looking for > " + name);
        foreach(CastableObject item in _pendingEffects)
        {
            if(item.name == name)
            {
                Debug.Log("Found one!");
                CastGameObject(item);
            }
        }
    }

    public void MeetCondition(ConditionType condition)
    {
        StartCoroutine(AnimationConditionCoroutine(condition));
    }

    public void ListenNextAttack()
    {
        isInputEnabled = true;
        if (_currentAttack.Next != null)
        {
            _attackStatus = AttackStatus.Sequence;
        }
    }

    IEnumerator AnimationConditionCoroutine(ConditionType condition)
    {
        _animator.speed = 0f;
        _conditionTimer = 0f;

        // Charged attack specifics
        if (condition == ConditionType.UntilChargeRelease) {
            SummonEffect("Charge");
        }
        //

        bool ConditionMet = true;

        while (ConditionMet)
        {
            if(condition == ConditionType.UntilTouchingGround) ConditionMet = !_isTouchingGround;
            if (condition == ConditionType.UntilButtonRelease || condition == ConditionType.UntilChargeRelease) ConditionMet = _attackButtonHeld;

            _conditionTimer += Time.deltaTime;
            yield return null;
        }

        // Charged attack specifics
        if (condition == ConditionType.UntilChargeRelease)
        {
            if (_conditionTimer > 1f)
                _conditionTimer = 1f;
            _attackCharge = (_conditionTimer * 0.8f) + 0.2f;

            foreach (GameObject item in _attackHeldObjects)
            {
                item.GetComponent<IAttackHoldable>()?.ReleaseButton();
            }
        }
        //

        _animator.speed = 1f;
    }

    void AttackCommand()
    {
        Attack current;
        if (_isTouchingGround)
        {
            if (_attackStrengthType == AttackStrengthType.StrongAttack)
            {
                if (_Dpad.Up)                                               // Up directional
                    current = attackCollection.heavyUp;
                else if (_Dpad.Down)                                        // Down directional
                    current = attackCollection.heavyDown;
                else if (_IsHoldingSprint && (_Dpad.Right || _Dpad.Left))   // Dash
                    current = attackCollection.heavyDash;
                else                                                        // Neutral directional
                    current = attackCollection.heavyNeutral;
            }
            else
            {
                if (_Dpad.Up)                                               // Up directional
                    current = attackCollection.lightUp;
                else if (_Dpad.Down)                                        // Down directional
                    current = attackCollection.lightDown;
                else if (_IsHoldingSprint && (_Dpad.Right || _Dpad.Left))   // Dash
                    current = attackCollection.lightDash;
                else                                                        // Neutral directional
                    current = attackCollection.lightNeutral;
            }
                
        }
        else
        {
            if (_attackStrengthType == AttackStrengthType.StrongAttack)
                current = attackCollection.heavyAerial;
            else
                current = attackCollection.lightAerial;
        }

        _currentAttack = current;
    }

    void CastAttack(Attack atk)
    {
        _castableHitbox = atk.Hitbox;
        // isControlLock = atk.LockMovement;

        _pendingEffects = (CastableObject[])atk.Effects.Clone();        
    }

    void CastHitbox(CastableHitbox hitbox)
    {
        GameObject HitboxObj = Instantiate(hitbox.hitbox);

        AttackMessage newAtk = new AttackMessage();
        newAtk.Damage = (int)(hitbox.dmg * _attackCharge);
        newAtk.Knockback = _attackCharge;
        newAtk.ForceDirection = new Vector2(hitbox.forceDirection.x * (_IsFacingRight ? 1 : -1), hitbox.forceDirection.y);
        newAtk.AttackingTeam = Team;

        // Fix rotations not being applied depending on player orientation
        HitboxObj.GetComponent<IHitbox>()?.SetTransform(transform.position + new Vector3(hitbox.offset.x * (_IsFacingRight ? 1 : -1), hitbox.offset.y, hitbox.offset.z), hitbox.scale, transform.rotation * Quaternion.Euler(hitbox.rotation));
        HitboxObj.GetComponent<IHitbox>()?.SetAttackMessage(newAtk);

        HitboxObj.transform.parent = transform;
        _hitboxObj = HitboxObj;

        _attackHeldObjects.Add(HitboxObj);
    }

    void CastGameObject(CastableObject castObj)
    {
        Debug.Log("Invoking > "+ castObj.name);
        GameObject EffectObj = Instantiate(castObj.obj, transform.position, Quaternion.identity);

        EffectObj.GetComponent<IAttackHoldable>()?.SetTarget(gameObject);

        if ((_IsFacingRight ? 1 : -1) < 0)
            EffectObj.transform.Rotate(new Vector3(0, 180, 0));

        Vector3 newOffset = castObj.offset;
        newOffset.x *= (_IsFacingRight ? 1 : -1);
        EffectObj.GetComponent<IAttackHoldable>()?.SetOffset(newOffset);

        EffectObj.transform.position += newOffset;
        EffectObj.transform.Rotate(castObj.rotation);
        EffectObj.transform.localScale = castObj.scale;
        _attackHeldObjects.Add(EffectObj);
    }

    AttackStrengthType EnumAttack(string name)
    {
        switch (name)
        {
            case "Strong Attack":
                return AttackStrengthType.StrongAttack;
            case "Light Attack":
                return AttackStrengthType.LightAttack;
            default:
                return AttackStrengthType.None;
        }
    }

    #endregion
    
    public void TakeDamage(AttackMessage attackMessage)
    {
        
    }

}
