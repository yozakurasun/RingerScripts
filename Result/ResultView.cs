using CharacterTypeEnums;
using Cysharp.Threading.Tasks;
using LitMotion;
using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Assets.MAIN.Common.Scripts.Domain;

public class ResultView : MonoBehaviour
{
    [SerializeField] private ResultSpriteInfo _resultSpriteInfo;
    [SerializeField] private List<RectTransform> _resultBtns = new List<RectTransform>();
    [SerializeField] private float _changeSizeDuration = 0.2f;
    [SerializeField] private float _moveButtonSizeOffset = 0.8f;
    [SerializeField] private float _selectButtonSizeOffset = 0.9f;

    [SerializeField] private TextMeshProUGUI _resultPointView;
    [SerializeField] private GameResultData _gameResultData;
    [SerializeField] private Image _bg;
    [SerializeField] private Image _winTextImage;
    [SerializeField] private Image _winPlayerImage;

    private bool _isAnim = false;
    public bool IsAnim => _isAnim;
    private bool _isTransition = false;
    private int _currentSelectIndex = 0;

    private FadeService _fadeService;
    private CancellationTokenSource _fadeCts = new();
    private CancellationTokenSource _cts = new();
    private Action _removeInputEvent;

    public void Initialize(Action removeInputEvent)
    {
        _removeInputEvent = removeInputEvent;
        _cts = new CancellationTokenSource();
        _fadeService = FadeService.Instance;
        var info = _resultSpriteInfo.GetSpriteInfo(_gameResultData.WinnerTeam);
        _bg.sprite = info.BG;
        _winTextImage.sprite = info.WinTextSprite;
        _winPlayerImage.sprite = info.WinPlayerSprite;
        _resultPointView.text = $"{_gameResultData.RedTeamPoint} - {_gameResultData.BlueTeamPoint}";
        _fadeService.DoFade(true, _fadeCts.Token).Forget();
    }

    public async UniTask ChangeCursorPos(int cursorIndex)
    {
        if (_isTransition == true) return;
        if (cursorIndex == _currentSelectIndex) return;
        _isAnim = true;
        SoundService.Instance.PlaySE(SEType.Select);
        _cts = new CancellationTokenSource();
        Vector2 sizeOffset = new Vector2(_moveButtonSizeOffset, _moveButtonSizeOffset);
        List<UniTask> tasks = new List<UniTask>();
        tasks.Add(ChangeSizeAnim(Vector2.one, sizeOffset, _changeSizeDuration, _resultBtns[_currentSelectIndex], Ease.Linear));
        tasks.Add(ChangeSizeAnim(sizeOffset, Vector2.one, _changeSizeDuration, _resultBtns[cursorIndex], Ease.Linear));
        await UniTask.WhenAll(tasks);

        _currentSelectIndex = cursorIndex;
        _isAnim = false;
    }

    public async UniTask SelectButtonAnim(int cursorIndex)
    {
        _isAnim = true;
        _cts = new CancellationTokenSource();
        Vector2 sizeOffset = new Vector2(_selectButtonSizeOffset, _selectButtonSizeOffset);
        await ChangeSizeAnim(Vector2.one, sizeOffset, _changeSizeDuration / 2, _resultBtns[cursorIndex], Ease.Linear);
        await ChangeSizeAnim(sizeOffset, Vector2.one, _changeSizeDuration / 2, _resultBtns[cursorIndex], Ease.Linear);

        _isAnim = false;
    }

    public void SelectButton()
    {
        if (_isAnim || _isTransition) return;
        SelectButtonAnim(_currentSelectIndex).Forget();
        SoundService.Instance.PlaySE(SEType.Decision);
        _isTransition = true;
        _removeInputEvent?.Invoke();
        switch (_currentSelectIndex)
        {
            case 0:
                BackToTeamSelect();
                break;
            case 1:
                PlayAgain();
                break;
            case 2:
                BackToMenu();
                break;
        }
    }

    #region ボタン関数
    private async void BackToTeamSelect()
    {
        Debug.Log("BackTeamSelct");
        _cts = new CancellationTokenSource();
        await _fadeService.DoFade(false, _fadeCts.Token);
        SceneManager.LoadScene("CharaSelectTestScene");
    }

    private async void PlayAgain()
    {
        Debug.Log("PlayAgain");
        _cts = new CancellationTokenSource();
        await _fadeService.DoFade(false, _fadeCts.Token);
        SceneManager.LoadScene("MainGameScene");
    }

    private async void BackToMenu()
    {
        Debug.Log("BackTitle");
        _cts = new CancellationTokenSource();
        await _fadeService.DoFade(false, _fadeCts.Token);
        SceneManager.LoadScene("StartMenuScene");
    }
    #endregion

    private async UniTask ChangeSizeAnim(Vector2 start, Vector2 end, float duration, RectTransform target, Ease ease)
    {
        try
        {
            await LMotion.Create(start, end, duration)
                .WithEase(ease)
                .Bind(size =>
                {
                    target.localScale = new Vector3(size.x, size.y, 1f);
                }).ToUniTask(_cts.Token); 
            target.localScale = end;
        }
        catch
        {

        }
    }

    private void OnDestroy()
    {
        _cts?.Dispose();
        _cts = null;
    }
}
