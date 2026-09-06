using UniRx;
using UnityEngine;
using UnityEngine.InputSystem;
using System;

public class ResultModel : IDisposable
{
    private readonly ReactiveProperty<Vector2> _input = new();
    public IReadOnlyReactiveProperty<Vector2> Input => _input;

    private readonly ReactiveProperty<bool> _select = new();
    public IReadOnlyReactiveProperty<bool> Select => _select;

    private int _cursorIndex = 0;
    public int CursorIndex => _cursorIndex;
    private int _maxCursorIndex = 2;

    private InputAction _inputActionMove;
    private InputAction _inputActionSelect;

    public void Initialize()
    {
        SetSelect(false);
        _inputActionMove = new InputAction("Move", InputActionType.Value, "<Gamepad>/leftStick");
        _inputActionSelect = new InputAction("Select", InputActionType.Button, "<Gamepad>/buttonSouth");
        _inputActionMove.Enable();
        _inputActionSelect.Enable();
        _inputActionMove.performed += OnMove;
        _inputActionSelect.started += OnSelect;
    }

    public void SetSelect(bool isSelect) => _select.Value = isSelect;

    public void ChangeCorsorIndex(bool isUp)
    {
        if (isUp)
        {
            if (_cursorIndex <= 0) return;
            _cursorIndex--;
        }
        else
        {
            if (_cursorIndex >= _maxCursorIndex) return;
            _cursorIndex++;
        }
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        Debug.Log(context.control.device.name);
        if (context.performed == false) return;
        _input.Value = context.ReadValue<Vector2>();
    }

    private void OnSelect(InputAction.CallbackContext context)
    {
        if (context.started == false) return;
        SetSelect(true);
    }

    public void RemoveInputEvent()
    {
        _inputActionMove.performed -= OnMove;
        _inputActionSelect.started -= OnSelect;
        _inputActionMove.Disable();
        _inputActionSelect.Disable();
    }

    public void Dispose()
    {
        RemoveInputEvent();
        _input.Dispose();
        _select.Dispose();
    }
}
