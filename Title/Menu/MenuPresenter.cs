using System;
using UnityEngine;
using UniRx;

public class MenuPresenter : IDisposable
{
    private readonly MenuView _menuView;
    private MenuModel _menuModel;
    private Action<bool> _displayMenuAction;//Menuを表示非表示するイベント関数

    public MenuPresenter(MenuView menuView, MenuModel menuModel)
    {
        _menuView = menuView;
        _menuModel = menuModel;
        _menuView.Initialize(_menuModel.AddVideoLoopCount);//Viewの初期化
    }

    public void Initialize()
    {
        _menuModel.SetAutoScrollEvent(() => InvokeScrollEvent(), _menuView.AutoScrollIntervalCount);

        Observable.EveryUpdate().Subscribe(_ =>
        {
            if (_menuModel.IsInputPerform == false) return;

            if(_menuModel.CurrentMenuType.Value == MenuType.Sound)
            {
                _menuView.MoveVolumeSlider(_menuModel.Input.Value, _menuModel.CurrentAudioType.Value);
            }
            else if(_menuModel.CurrentMenuType.Value == MenuType.Credit) _menuView.MoveCreditSlider(_menuModel.Input.Value);

        });

        _menuModel.Input.Subscribe(input =>
        {
            if (_menuModel.CurrentMenuType.Value == MenuType.Rule) _menuView.MoveContent(_menuModel.Input.Value, true);
            else if (_menuModel.CurrentMenuType.Value == MenuType.Control) _menuView.MoveContent(_menuModel.Input.Value, false);
            else if (_menuModel.CurrentMenuType.Value == MenuType.Sound && _menuModel.IsMoveableVolumeType == true)
            {
                if (_menuModel.Input.Value.y > 0) _menuModel.ChangeAudioType(true);
                else if (_menuModel.Input.Value.y < 0) _menuModel.ChangeAudioType(false);                                
            }
        });

        _menuModel.Select.Subscribe(select =>
        {
            if (select == false) return;

            if (_menuModel.CurrentMenuType.Value == MenuType.Back)
            {
                _displayMenuAction?.Invoke(false);//Menuを非表示にする
                Debug.Log(_displayMenuAction == null);
            }
            else if (_menuModel.CurrentMenuType.Value == MenuType.Sound)
            {
                if(_menuModel.IsMoveableVolumeType == true)
                {
                    _menuView.SetVolumeAnim(true);//音量スライダーを操作可能にする
                    _menuModel.SetMoveableVolumeType(false);//音量スライダーの選択カーソルの操作を不可能にする
                }               
            }

            _menuModel.SetSelect(false);
        });

        _menuModel.Cancel.Subscribe(cancel =>
        {
            if (cancel == false) return;

            if (_menuModel.CurrentMenuType.Value == MenuType.Sound)
            {
                if (_menuModel.IsMoveableVolumeType == false)
                {
                    _menuView.SetVolumeAnim(false);//音量スライダーを操作不可能にする
                    _menuModel.SetMoveableVolumeType(true);//音量スライダーの選択カーソルの操作を可能にする
                }             
            }

            _menuModel.SetCancel(false);
        });

        _menuModel.CurrentMenuType.Subscribe(menuType =>
        {
            _menuView.ChangeMenuViewGroup(menuType);//Menuの表示切り替え
        });

        _menuModel.CurrentAudioType.Subscribe(volumeType =>
        {
            if (_menuModel.CurrentMenuType.Value == MenuType.Sound) _menuView.ChangeCurrentVolumeType(volumeType);//音量スライダーの選択カーソルの表示切り替え
        });
    }

    public void SetDisplayMenuAction(Action<bool> action) => _displayMenuAction = action;

    public void DisplayMenu(bool isDisplay)
    {
        _menuView.DisplayMenu(isDisplay);
    }

    private void InvokeScrollEvent()
    {
        if (_menuModel.CurrentMenuType.Value == MenuType.Rule) _menuView.MoveContent(new Vector2(1, 0), true);
        else if( _menuModel.CurrentMenuType.Value == MenuType.Control) _menuView.MoveContent(new Vector2(1, 0), false);
    }

    public void Dispose()
    {
        _menuModel.Dispose();
    }
}
