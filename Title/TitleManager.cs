using Assets.MAIN.Common.Scripts.Domain;
using System;
using System.Collections.Generic;
using VContainer;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class TitleManager : VContainer.Unity.IInitializable, IDisposable
{
    private StartMenuPresenter _startMenuPresenter;
    private MenuPresenter _menuPresenter;
    private List<ITitleInput> _titleInputs;
    private ITitleInput _currentTitleInput;

    private event Action<bool> _displayMenuEvent;

    [Inject]
    public TitleManager
    (
        StartMenuPresenter startMenuPresenter,
        StartMenuModel startMenuModel,
        StartMenuView startMenuView,
        MenuPresenter menuPresenter,
        MenuModel menuModel,
        MenuView menuView
    )
    {
        _startMenuPresenter = startMenuPresenter;
        _menuPresenter = menuPresenter;
        _titleInputs = new List<ITitleInput>()
        {
            startMenuModel as ITitleInput,
            menuModel as ITitleInput,
        };
        _displayMenuEvent += DisplayMenu;
        _startMenuPresenter.SetStartMenuAction(_displayMenuEvent);
        _menuPresenter.SetDisplayMenuAction(_displayMenuEvent);
    }

    public void Initialize()
    {
        _currentTitleInput = _titleInputs[0];
        SoundService.Instance.PlayBGM(BGMType.Title).Forget();
        _currentTitleInput.Initialize();
        _startMenuPresenter.Initialize();
        _menuPresenter.Initialize();
    }

    public void DisplayMenu(bool isDisplay)
    {
        ChangeInput(isDisplay ? 1 : 0);//メニュー表示非表示に応じてInputの登録先変更
        _menuPresenter.DisplayMenu(isDisplay);
    }

    private void ChangeInput(int iInputIndex)
    {
        Debug.Log($"SetInput {iInputIndex}");
        _currentTitleInput.RemoveInputActionEvent();
        _currentTitleInput = _titleInputs[iInputIndex];
        _currentTitleInput.Initialize();
    }

    public void Dispose()
    {
        _startMenuPresenter.Dispose();
        _menuPresenter.Dispose();
    }
}
