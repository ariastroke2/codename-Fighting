using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerSlot : MonoBehaviour
{
    // Connect controller to player
    private PlayerActions _actionsScript;
    private Dpad _dpad;

    void Start()
    {
        _actionsScript = GetComponent<PlayerActions>();

        _dpad = new Dpad();
        _actionsScript.AssignDpad(ref _dpad);

        _actionsScript.Team = 1;
    }

    private void Update()
    {
        
    }

    public void DirectionalInput(InputAction.CallbackContext ctx)
    {
        Debug.Log("hiest hi");
        Direction button = Enum.Parse<Direction>(ctx.action.name);
        if (ctx.started)
            _dpad.Press(button);
        if (ctx.canceled)
            _dpad.Release(button);
    }

    public void ExecuteAttack(InputAction.CallbackContext ctx)
    {
        if (ctx.performed)
            _actionsScript.ExecuteInput(ctx.action.name);
        if (ctx.canceled)
            _actionsScript.ReleaseInput(ctx.action.name);
    }
}
