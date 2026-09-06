using System;
using UniRx;
using UnityEngine;
using UnityEngine.InputSystem;

public class MenuModel : ITitleInput, IDisposable
{
    private readonly ReactiveProperty<Vector2> _input = new();
    public IReadOnlyReactiveProperty<Vector2> Input => _input;

    private readonly ReactiveProperty<bool> _select = new();
    public IReadOnlyReactiveProperty<bool> Select => _select;

    private readonly ReactiveProperty<bool> _cancel = new();
    public IReadOnlyReactiveProperty<bool> Cancel => _cancel;

    private ReactiveProperty<MenuType> _currentMenuType = new();
    public IReadOnlyReactiveProperty<MenuType> CurrentMenuType => _currentMenuType;

    private ReactiveProperty<AudioType> _currentAudioType = new();
    public IReadOnlyReactiveProperty<AudioType> CurrentAudioType => _currentAudioType;

    private int _currentVideoLoopCount = 0;
    private float _autoScrollIntervalCount;
    private Action _scrollEvent;

    public bool IsMoveableInput = true;
    public bool IsInputPerform = false;

    public bool IsMoveableVolumeType = false;

    private InputAction _inputActionMove;
    private InputAction _inputActionSelect;
    private InputAction _inputActionCancel;
    private InputAction _inputActionMenuLR;

    MenuModel()
    {
        _inputActionMove = new InputAction("Move", InputActionType.Value, "<Gamepad>/leftStick");
        _inputActionSelect = new InputAction("Select", InputActionType.Button, "<Gamepad>/buttonSouth");
        _inputActionCancel = new InputAction("Cancel", InputActionType.Button, "<Gamepad>/buttonEast");
        _inputActionMenuLR = new InputAction("MenuLR", InputActionType.Value);
        _inputActionMenuLR.AddCompositeBinding("2DVector")
            .With("Left", "<Gamepad>/leftShoulder")
            .With("Right", "<Gamepad>/rightShoulder");
    }

    public void Initialize()
    {
        _inputActionMove.Enable();
        _inputActionSelect.Enable();
        _inputActionCancel.Enable();
        _inputActionMenuLR.Enable();
        _inputActionMove.performed += OnMove;
        _inputActionMove.canceled += OnMove;
        _inputActionSelect.started += OnSelect;
        _inputActionCancel.started += OnCancel;
        _inputActionMenuLR.performed += OnMenuLR;
        _currentMenuType.Value = MenuType.Rule;
    }

    public void SetSelect(bool isSelect) => _select.Value = isSelect;

    public void SetCancel(bool isCancel) => _cancel.Value = isCancel;

    public void SetMoveableVolumeType(bool isMoveable) => IsMoveableVolumeType = isMoveable;

    private void ChangeMenuType(bool isRight)
    {
        if(isRight)
        {
            if(_currentMenuType.Value + 1 == MenuType.Max) return;
            _currentMenuType.Value++;
        }
        else
        {
            if(_currentMenuType.Value - 1 == MenuType.None) return;
            _currentMenuType.Value--;
        }

        if (_currentMenuType.Value == MenuType.Sound)
        {
            _currentAudioType.Value = AudioType.MasterVolume;            
        }

        SetCancel(true);
    }

    public void ChangeAudioType(bool isUp)
    {
        if (IsMoveableInput == false) return;
        IsMoveableInput = false;

        if(isUp)
        {
            if(_currentAudioType.Value - 1 == AudioType.None) return;
            _currentAudioType.Value--;
        }
        else
        {
            if(_currentAudioType.Value + 1 == AudioType.Max) return;
            _currentAudioType.Value++;
        }
    }

    public void SetAutoScrollEvent(Action scrollEvent, int loopIndex)
    {
        _scrollEvent = scrollEvent;
        _autoScrollIntervalCount = loopIndex;
    }

    public void AddVideoLoopCount()
    {
        _currentVideoLoopCount++;
        if(_currentVideoLoopCount >= _autoScrollIntervalCount)
        {
            _scrollEvent?.Invoke();
            _currentVideoLoopCount = 0;
        }
    }

    public void ResetLoopCount()
    {
        _currentVideoLoopCount = 0;
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            IsInputPerform = true;
            _input.Value = context.ReadValue<Vector2>();
            ResetLoopCount();
        }
        else if (context.canceled)
        {
            IsInputPerform = false;
            _input.Value = Vector2.zero;
            IsMoveableInput = true;

            if (_currentAudioType.Value == AudioType.SEVolume && IsMoveableVolumeType == false) Debug.Log("TestSE!");
        }
    }

    private void OnSelect(InputAction.CallbackContext context)
    {
        if (context.started == false) return;
        SetSelect(true);
        ResetLoopCount();
    }

    private void OnCancel(InputAction.CallbackContext context)
    {
        if (context.started == false) return;
        SetCancel(true);
        ResetLoopCount();
    }

    private void OnMenuLR(InputAction.CallbackContext context)
    {
        if (context.performed == false) return;
        Vector2 input = context.ReadValue<Vector2>();

        if (input.x > 0) ChangeMenuType(true);
        else if (input.x < 0) ChangeMenuType(false);

        ResetLoopCount();
    }

    public void RemoveInputActionEvent()
    {
        _inputActionMove.performed -= OnMove;
        _inputActionMove.canceled -= OnMove;
        _inputActionSelect.started -= OnSelect;
        _inputActionCancel.started -= OnCancel;
        _inputActionMenuLR.performed -= OnMenuLR;
        _inputActionMove.Disable();
        _inputActionSelect.Disable();
        _inputActionCancel.Disable();
        _inputActionMenuLR.Disable();
    }

    public void Dispose()
    {
        RemoveInputActionEvent();
        _inputActionMove.Dispose();
        _inputActionSelect.Dispose();
        _inputActionCancel.Dispose();
        _inputActionMenuLR.Dispose();
    }
}
