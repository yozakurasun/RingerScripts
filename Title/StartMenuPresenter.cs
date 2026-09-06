using UniRx;
using Cysharp.Threading.Tasks;
using System;
using UnityEngine;

public class StartMenuPresenter : IDisposable
{
    private readonly StartMenuView _startMenuView;
    private readonly StartMenuModel _startMenuModel;
    private Action<bool> _displayMenuAction;//Menuを表示非表示するイベント関数

    public StartMenuPresenter(StartMenuView startMenuView, StartMenuModel startMenuModel)
    {
        _startMenuView = startMenuView;
        _startMenuModel = startMenuModel;
    }

    public void Initialize()
    {
        _startMenuView.Initialize
            (
                _displayMenuAction,
                (isEntryView) => _startMenuModel.SetIsEntryView(isEntryView),
                () => _startMenuModel.RemoveInputActionEvent()
            );//Viewにイベント登録

        _startMenuModel.Input.Subscribe(input =>
        {
            if (_startMenuView.IsAnim == true) return;

            if (input.y > 0) _startMenuModel.ChangeCorsorIndex(true);
            else if (input.y < 0) _startMenuModel.ChangeCorsorIndex(false);

            _startMenuView.ChangeCursorPos(_startMenuModel.CursorIndex).Forget();
        });

        _startMenuModel.Select.Subscribe(select =>
        {
            if (select == false || _startMenuView.IsAnim == true) return;

            _startMenuView.SelectButton(_startMenuModel.CursorIndex);
            _startMenuModel.SetSelect(false);

            Debug.Log("Title Select!");
        });

        _startMenuModel.Entry.Subscribe(entry =>
        {
            if (entry == false || _startMenuView.IsAnim == true) return;
            _startMenuView.DisplayEntry();
            _startMenuModel.SetEntry(false);
            _startMenuModel.SetIsEntryView(true);
            Debug.Log("Title Entry!");
        });
    }

    public void SetStartMenuAction(Action<bool> displayMenuAction)
    {
        _displayMenuAction = displayMenuAction;
    }

    public void Dispose()
    {
        _startMenuModel.Dispose();
    }
}
