using System;
using UniRx;
using UnityEngine;
using UnityEngine.InputSystem;

public class StartMenuModel : ITitleInput, IDisposable
{
    private readonly ReactiveProperty<Vector2> _input = new();
    public IReadOnlyReactiveProperty<Vector2> Input => _input;

    private readonly ReactiveProperty<bool> _select = new();
    public IReadOnlyReactiveProperty<bool> Select => _select;

    private readonly ReactiveProperty<bool> _entry = new();
    public IReadOnlyReactiveProperty<bool> Entry => _entry;

    private int _cursorIndex = 0;
    public int CursorIndex => _cursorIndex;
    private int _maxCursorIndex = 2;
    private InputAction _inputActionMove;
    private InputAction _inputActionSlect;
    private InputAction _inputActionEntry;
    private bool _isViewEntryPanel = false;

    StartMenuModel()
    {
        _select.Value = false;
        _entry.Value = false;
        //イベントの登録
        _inputActionMove = new InputAction("Move", InputActionType.Value, "<Gamepad>/leftStick");
        _inputActionSlect = new InputAction("Select", InputActionType.Button, "<Gamepad>/buttonSouth");
        _inputActionEntry = new InputAction("Entry", InputActionType.Button, "<Gamepad>/buttonWest");
        PlayerEntryManager.Instance.SetCloseEntryPanelAction(() => SetIsEntryView(false));
    }

    public void Initialize()
    {
        _inputActionMove.Enable();
        _inputActionSlect.Enable();
        _inputActionEntry.Enable();
        _inputActionMove.performed += OnMove;
        _inputActionSlect.started += OnSelect;
        _inputActionEntry.started += OnEntry;
    }

    public void SetSelect(bool isSelect) => _select.Value = isSelect;

    public void SetEntry(bool isEntry) => _entry.Value = isEntry;

    public void SetIsEntryView(bool isViewEntryPanel) => _isViewEntryPanel = isViewEntryPanel;

    public void ChangeCorsorIndex(bool isUp)
    {
        if (isUp)
        {
            if(_cursorIndex <= 0) return;
            _cursorIndex--;
        }
        else
        {
            if(_cursorIndex >= _maxCursorIndex) return;
            _cursorIndex++;
        }
    }

    private void OnMove(InputAction.CallbackContext context)
    {
        if(_isViewEntryPanel) return;
        if (context.performed == false) return;
        _input.Value = context.ReadValue<Vector2>();
    }

    private void OnSelect(InputAction.CallbackContext context)
    {
        if (_isViewEntryPanel) return;
        if (context.started == false) return;
        SetSelect(true);
    }

    private void OnEntry(InputAction.CallbackContext context)
    {
        if (_isViewEntryPanel) return;
        if (context.started == false) return;
        SetEntry(true);
    }

    public void RemoveInputActionEvent()
    {
        _inputActionMove.performed -= OnMove;
        _inputActionSlect.started -= OnSelect;
        _inputActionEntry.started -= OnEntry;
        _inputActionMove.Disable();
        _inputActionSlect.Disable();
        _inputActionEntry.Disable();
        _inputActionSlect.Disable();
    }

    public void Dispose()
    {
        RemoveInputActionEvent();
        _inputActionMove.Dispose();
        _inputActionSlect.Dispose();
        _inputActionEntry.Dispose();
    }
}
