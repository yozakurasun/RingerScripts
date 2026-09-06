using Assets.MAIN.Common.Scripts.Domain;
using Cysharp.Threading.Tasks;
using LitMotion;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StartMenuView : MonoBehaviour
{
    [SerializeField] private List<RectTransform> _startMenuBtns;
    [SerializeField] private float _changeSizeDuration = 0.2f;
    [SerializeField] private float _moveButtonSizeOffset = 0.8f;
    [SerializeField] private float _selectButtonSizeOffset = 0.9f;
    [SerializeField] private PlayerDeviceInfoData _playerDeviceInfoData;
    [SerializeField] private List<RectTransform> _redHole;
    [SerializeField] private float _redHoleRotateDuration = 5f;
    [SerializeField] private List<RectTransform> _blueHole;
    [SerializeField] private float _blueHoleRotateDuration = 5f;
    private int _currentSelectIndex = 0;
    private bool _isStart = false;
    private bool _isAnim = false;
    public bool IsAnim => _isAnim;
    private Action<bool> _displayMenuEvent;
    private Action<bool> _setIsEntryViewAction;
    private Action _removeInputAction;

    private CancellationTokenSource _fadeCts = new();
    private CancellationTokenSource _cts = new();
    private CancellationTokenSource _redHoleCts = new();
    private CancellationTokenSource _blueHoleCts = new();

    private PlayerEntryManager _playerEntryManager;
    private FadeService _fadeService;


    private void Awake()
    {
        _playerEntryManager = PlayerEntryManager.Instance;
        _fadeService = FadeService.Instance;
        _fadeService.Initialize();
        _fadeService.DoFade(true, _fadeCts.Token).Forget();
    }

    public void Initialize(Action<bool> displayMenuEvent, Action<bool> setIsEntryViewAction, Action removeInputAction)
    {
        _displayMenuEvent = displayMenuEvent;
        _setIsEntryViewAction = setIsEntryViewAction;
        _removeInputAction = removeInputAction;
        TitleHoleAnim();
    }

    public async UniTask ChangeCursorPos(int cursorIndex)
    {
        if (cursorIndex == _currentSelectIndex) return;
        _isAnim = true;
        SoundService.Instance.PlaySE(SEType.Select);
        _cts = new CancellationTokenSource();
        Vector2 sizeOffset = new Vector2(_moveButtonSizeOffset, _moveButtonSizeOffset);
        List<UniTask> tasks = new List<UniTask>();
        tasks.Add(ChangeSizeAnim(Vector2.one, sizeOffset, _changeSizeDuration, _startMenuBtns[_currentSelectIndex], Ease.Linear));
        tasks.Add(ChangeSizeAnim(sizeOffset, Vector2.one, _changeSizeDuration, _startMenuBtns[cursorIndex], Ease.Linear));
        await UniTask.WhenAll(tasks);

        _currentSelectIndex = cursorIndex;
        _isAnim = false;
    }

    public void DisplayEntry()
    {
        _playerEntryManager.Initialize();
    }

    public void TitleHoleAnim()
    {
        _redHoleCts = new CancellationTokenSource();
        _blueHoleCts = new CancellationTokenSource();
        _redHole.ForEach(hole => ChangeRotateAnim(Vector3.zero, new Vector3(0,0, -360), _redHoleRotateDuration, hole, Ease.Linear, _redHoleCts, -1, LoopType.Restart).Forget());
        _blueHole.ForEach(hole => ChangeRotateAnim(Vector3.zero, new Vector3(0, 0, -360), _blueHoleRotateDuration, hole, Ease.Linear, _blueHoleCts, -1, LoopType.Restart).Forget());
    }

    public async UniTask SelectButtonAnim(int cursorIndex)
    {
        if (_isStart) return;
        _isAnim = true;
        _cts = new CancellationTokenSource();
        Vector2 sizeOffset = new Vector2(_selectButtonSizeOffset, _selectButtonSizeOffset);
        await ChangeSizeAnim(Vector2.one, sizeOffset, _changeSizeDuration / 2, _startMenuBtns[cursorIndex], Ease.Linear);
        await ChangeSizeAnim(sizeOffset, Vector2.one, _changeSizeDuration / 2, _startMenuBtns[cursorIndex], Ease.Linear);

        _isAnim = false;
    }

    public void SelectButton(int cursorIndex)
    {
        SelectButtonAnim(cursorIndex).Forget();
        SoundService.Instance.PlaySE(SEType.Decision);
        switch (cursorIndex)
        {
            case 0:
                Debug.Log("GameStart");
                GameStartButton();
                break;
            case 1:
                Debug.Log("DisplayMenu");
                InvokeDisplayMenuEvent(true);
                break;
            case 2:
                Debug.Log("ExitGame");
                ExitGame();
                break;
        }
    }

    #region ボタン関数
    private async void GameStartButton()
    {
        if (_isStart == true) return;
        _isStart = true;
        if(_playerEntryManager.IsFinishEntry == false)
        {
            _playerEntryManager.IsStartGame = true;
            DisplayEntry();
            _setIsEntryViewAction?.Invoke(true);
            return;
        }
        await _fadeService.DoFade(false, _fadeCts.Token);
        SceneManager.LoadScene("CharaSelectTestScene");
    }

    public void InvokeDisplayMenuEvent(bool isDisplay) => _displayMenuEvent?.Invoke(isDisplay);

    public void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }
    #endregion

    #region Animation
    private async UniTask ChangeRotateAnim(Vector3 start, Vector3 end, float duration, RectTransform target, Ease ease, CancellationTokenSource cts, int loopCount = 0, LoopType loopType = LoopType.Yoyo)
    {
        try
        {
            await LMotion.Create(start, end, duration)
            .WithEase(ease)
            .WithLoops(loopCount, loopType)
            .Bind(size =>
            {
                target.localRotation = Quaternion.Euler(size);
            }).ToUniTask(cts.Token);
            target.localRotation = Quaternion.Euler(end);
        }
        catch
        {
            target.localRotation = Quaternion.Euler(end);
        }
    }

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
            target.localScale = end;
        }
    }
    #endregion

    private void OnDestroy()
    {
        _redHoleCts?.Cancel();
        _blueHoleCts?.Cancel();
        _redHoleCts = null;
        _blueHoleCts = null;
        _cts?.Dispose();
        _cts = null;
        _removeInputAction?.Invoke();
    }
}
