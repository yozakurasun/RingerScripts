using Assets.MAIN.Common.Scripts.Domain;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UniRx;
using UnityEngine;
using UnityEngine.InputSystem;
using VContainer;

public class ResultPresenter : VContainer.Unity.IInitializable, IDisposable
{
    private ResultModel _resultMedel;
    private ResultView _resultView;

    [Inject]
    public ResultPresenter
    (
        ResultModel resultMedel,
        ResultView resultView
    )
    {
        _resultMedel = resultMedel;
        _resultView = resultView;
    }

    public void Initialize()
    {
        _resultMedel.Initialize();
        SoundService.Instance.PlayBGM(BGMType.Result).Forget();

        _resultView.Initialize(_resultMedel.RemoveInputEvent);

        _resultMedel.Input.Subscribe(input =>
        {
            if (_resultView.IsAnim == true) return;

            if (input.y > 0) _resultMedel.ChangeCorsorIndex(true);
            else if (input.y < 0) _resultMedel.ChangeCorsorIndex(false);

            _resultView.ChangeCursorPos(_resultMedel.CursorIndex).Forget();
        });

        _resultMedel.Select.Subscribe(select =>
        {
            if (select == false || _resultView.IsAnim == true) return;
            _resultMedel.SetSelect(false);
            _resultView.SelectButton();           
        });
    }

    public void Dispose()
    {
        _resultMedel.Dispose();
    }
}
