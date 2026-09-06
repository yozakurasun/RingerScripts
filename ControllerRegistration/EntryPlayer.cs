using CharacterTypeEnums;
using CommonStringValues.CharacterSelection;
using Cysharp.Threading.Tasks;
using LitMotion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EntryPlayer : MonoBehaviour
{
    [SerializeField] private bool _isReady = false;
    public bool IsReady => _isReady;
    [SerializeField] private TextMeshProUGUI _playerNumberText;
    [SerializeField] private TextMeshProUGUI _playerReadyText;
    [SerializeField] private Image _controllerImageRed;
    [SerializeField] private Image _controllerImageBlue;
    [Serializable]
    public class ControllerContent
    {
        public Image ControllerImage;
        public TeamType TeamType;
    }   
    [SerializeField] private List<ControllerContent> _controllerContent = new List<ControllerContent>();
    [SerializeField] private List<RectTransform> _teamAllows = new List<RectTransform>();
    [SerializeField] private RectTransform _controller;
    [SerializeField] private float _controllerWidth = 275f;
    [SerializeField] private float _controllerMoveDuration = 0.5f;
    [SerializeField] private float _controllerSizeChangeDuration = 0.25f;
    [SerializeField] private Vector2 _controllerAllowSizeOffset = new Vector2(1.5f, 1.5f);
    [SerializeField] private Vector2 _controllerSizeOffset = new Vector2(1.2f, 1.2f);
    [SerializeField] private Color _controllerColorOffset = new Color(0.5f, 0.5f, 0.5f, 1f);
    private PlayerEntryManager _playerEntryManager;
    private PlayerInput _playerInput;
    private int _playerIndex;
    private TeamType _currentTeamType = TeamType.None;
    public TeamType CurrentTeamType => _currentTeamType;
    private CancellationTokenSource _cts;
    private bool _isMoving = false;
    [SerializeField]private bool _isSideChange = false;

    public void Initialize(int playerIndex)
    {
        if (_playerInput != null && _playerInput.gameObject != null) Destroy(_playerInput.gameObject);
        _playerEntryManager = PlayerEntryManager.Instance;
        SetReady(false);
        DisplayControllerImage(false);
        _playerIndex = playerIndex;
        _playerNumberText.text = $"{playerIndex + 1}P";
        _controller.localPosition = new Vector2(0, 0);
        //Index0,1のPlayerはCurrentTeamが赤スタートで2,3は青スタート
        _currentTeamType = playerIndex <= 1 ? TeamType.Red : TeamType.Blue; 
    }

    public void SetPlayerInput(PlayerInput playerInput)
    {
        _controller.localPosition = new Vector2(0, 0);
        SetControllerPos();
        DisplayControllerImage(true);
        _playerInput = playerInput;
        if (_playerInput == null) return;
        _playerInput.actions[InputParam.SELECT].performed += OnSelect;
        _playerInput.actions[InputParam.CANCEL].performed += OnCancel;
        _playerInput.actions[InputParam.MENU_LR].performed += OnMenuLR;
        //初期チームはIndexが0,1なら赤チーム、2,3なら青チーム
        _currentTeamType = (_playerIndex <= 1) ? TeamType.Red : TeamType.Blue;
    }

    public void DisplayControllerImage(bool isDisplay)
    {
        _controllerImageRed.gameObject.SetActive(isDisplay);
        _controllerImageBlue.gameObject.SetActive(isDisplay);
    }

    private void SetControllerPos()
    {
        if (_isSideChange)
        {
            _controllerContent.Add(_controllerContent[0]);
            _controllerContent.RemoveAt(0);
            _controllerContent[_controllerContent.Count - 1].ControllerImage.rectTransform.SetAsLastSibling();
            _isSideChange = false;
        }
        for (int i = 0; i < _controllerContent.Count; i++)
        {
            _controllerContent[i].ControllerImage.rectTransform.localPosition = new Vector2(i * _controllerWidth, 0);
        }
    }

    private async UniTask SlideController(int direction)
    {
        if (_isMoving == true) return;
        _isMoving = true;

        RectTransform allowAnimTarget;

        if (direction < 0)
        {//右のコンテンツを左に
            _controllerContent[_controllerContent.Count - 1].ControllerImage.rectTransform.localPosition -= new Vector3(_controllerWidth * _controllerContent.Count, 0, 0);
            _currentTeamType = _currentTeamType == TeamType.Red ? TeamType.Blue : TeamType.Red;
            allowAnimTarget = _teamAllows[0]; //左の矢印がアニメーション
        }
        else
        {
            _currentTeamType = _currentTeamType == TeamType.Red ? TeamType.Blue : TeamType.Red;
            allowAnimTarget = _teamAllows[1]; //右の矢印がアニメーション
        }

        Vector2 start = new Vector2(_controller.localPosition.x, 0);
        Vector2 end = new Vector2(start.x + (-direction * _controllerWidth), 0);

        List<UniTask> tasks = new List<UniTask>();
        _cts = new CancellationTokenSource();
        tasks.Add(MoveAnim(start, end, _controllerMoveDuration, _controller, Ease.OutCirc));
        tasks.Add(UniTask.Create(async () =>
        {
            await ChangeSizeAnim(Vector2.one, _controllerAllowSizeOffset, _controllerSizeChangeDuration, allowAnimTarget, Ease.Linear);
            await ChangeSizeAnim(_controllerAllowSizeOffset, Vector2.one, _controllerSizeChangeDuration, allowAnimTarget, Ease.Linear);
        }));
        await UniTask.WhenAll(tasks);

        // スライド後のリスト内のアイテムの順序を更新
        if (direction < 0)
        {
            _controllerContent.Insert(0, _controllerContent[_controllerContent.Count - 1]);
            _controllerContent.RemoveAt(_controllerContent.Count - 1);
            _controllerContent[0].ControllerImage.rectTransform.SetAsFirstSibling();
        }
        else
        {
            _controllerContent.Add(_controllerContent[0]);
            _controllerContent.RemoveAt(0);
            _controllerContent[_controllerContent.Count - 1].ControllerImage.rectTransform.SetAsLastSibling();
            _controllerContent[_controllerContent.Count - 1].ControllerImage.rectTransform.localPosition += new Vector3(_controllerWidth * _controllerContent.Count, 0, 0);
        }

        _isSideChange = !_isSideChange;
        _isMoving = false;
    }

    public async UniTask ChangeSizeControllerAnim()
    {
        if (_isMoving) return;
        _isMoving = true;
        _cts = new CancellationTokenSource();
        await ChangeSizeAnim(Vector2.one, _controllerSizeOffset, _controllerSizeChangeDuration / 2, _controllerContent[0].ControllerImage.rectTransform, Ease.Linear);
        await ChangeSizeAnim(_controllerSizeOffset, Vector2.one, _controllerSizeChangeDuration / 2, _controllerContent[0].ControllerImage.rectTransform, Ease.Linear);
        _isMoving = false;
    }

    public void SetReady(bool isReady)
    {               
        if (isReady)
        {
            if(_playerEntryManager.IsMaxTeamPlayers(_currentTeamType) == true)
            {
                //チームが最大人数の場合は準備完了にできない
                Debug.Log($"IsMaxTeam => {_currentTeamType}");
                return;
            }
            _isReady = true;
            _playerEntryManager.SetPlayerEntryTeam(_playerIndex, _currentTeamType);
        }
        else
        {
            _isReady = false;
            _playerEntryManager.SetPlayerEntryTeam(_playerIndex, TeamType.None);           
        }
        _playerReadyText.text = isReady ? "ENTRY" : "";
        _playerEntryManager.CheckReady();
    }

    public void ChangeControllerColer(TeamType teamType, bool isGrayOut)
    {
        if (isGrayOut == true)
        {
            if(_isReady == true && _currentTeamType == teamType) return;
            ControllerContent controllerContent = _controllerContent.FirstOrDefault(x => x.TeamType == teamType);
            if (controllerContent != null) controllerContent.ControllerImage.color = _controllerColorOffset;
        }
        else
        {
            ControllerContent controllerContent = _controllerContent.FirstOrDefault(x => x.TeamType == teamType);
            if (controllerContent != null) controllerContent.ControllerImage.color = Color.white;
        }
    }

    private void OnSelect(InputAction.CallbackContext context)
    {
        Debug.Log($"OnSelect: Player {_playerIndex + 1}, context: {context.performed}");
        if (context.performed == false) return;
        if(_playerEntryManager.IsFinishEntry == true) return;      

        if(_playerEntryManager.IsAllReady == true)
        {
            //全員準備完了時の処理
            _playerEntryManager.FinishEntry();
            return;
        }
        if (_isReady == false) SetReady(true);
    }

    private void OnCancel(InputAction.CallbackContext context)
    {
        if (_playerEntryManager.IsFinishEntry == true) return;
        if (context.performed == false) return;

        if (_isReady == false)
        {
            //接続を解除する
            RemovePlayer();
        }
        else SetReady(false);
    }

    private void OnMenuLR(InputAction.CallbackContext context)
    {
        if(_isReady == true) return;
        if (_playerEntryManager.IsFinishEntry == true) return;
        if (context.performed == false) return;
        Vector2 input = context.ReadValue<Vector2>();
        if (input.x > 0.5f) SlideController(1).Forget();
        else if (input.x < -0.5f) SlideController(-1).Forget();
    }

    #region Animation
    private async UniTask MoveAnim(Vector2 start, Vector2 end, float duration, RectTransform target, Ease ease)
    {
        try
        {
            await LMotion.Create(start, end, duration)
                .WithEase(ease)
                .Bind(vector =>
                {
                    target.localPosition = new Vector2(vector.x, vector.y);
                }).ToUniTask(_cts.Token);
            target.localPosition = end;
        }
        catch
        {
            target.localPosition = end;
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

    private void RemovePlayer()
    {
        RemovePlayerInput();
        SetReady(false);
        DisplayControllerImage(false);
        PlayerEntryManager.Instance.RemovePlayer(_playerIndex);
    }

    private void RemovePlayerInput()
    {
        if (_playerInput == null) return;
        _playerInput.actions[InputParam.SELECT].performed -= OnSelect;
        _playerInput.actions[InputParam.CANCEL].performed -= OnCancel;
        _playerInput.actions[InputParam.MENU_LR].performed -= OnMenuLR;
        Destroy(_playerInput.gameObject);
        _playerInput = null;
    }

    private void OnDestroy()
    {
        RemovePlayerInput();
    }
}
