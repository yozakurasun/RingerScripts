using CharacterTypeEnums;
using CommonStringValues.CharacterSelection;
using Cysharp.Threading.Tasks;
using LitMotion;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerEntryManager : Singleton<PlayerEntryManager>
{
    [SerializeField] private PlayerDeviceInfoData _playerInfoData;
    [SerializeField] private CanvasGroup _entryWindowCanvasGroup;
    [SerializeField] private List<EntryPlayer> _playerEntryPanels = new List<EntryPlayer>();
    [SerializeField] private PlayerInput _playerPrefab;
    [SerializeField] private CanvasGroup _pressAnyKeyTextGroup;
    [SerializeField] private float _pressAnyKeyTextAnimDuration = 0.5f;
    private InputAction _inputAction;
    private List<TeamType> _playerSelectTeamTypes = new List<TeamType>();

    private bool _isFinishEntry = false;
    public bool IsFinishEntry => _isFinishEntry;

    private bool _isAllReady = false;
    public bool IsAllReady => _isAllReady;

    public bool IsStartGame { private get; set; } = false;
    private CancellationTokenSource _fadeCts = new();
    private CancellationTokenSource _cts = new();
    private Action _closeEntryPanelAction;

    protected override void Awake()
    {
        if (Instance != this)
        {
            Destroy(this);
            return;
        }
        DontDestroyOnLoad(this);
    }

    /// <summary>
    /// EntryPanelの初期化と登録画面の表示、入力アクションの登録
    /// </summary>
    public void Initialize()
    {
        if(SceneManager.GetActiveScene().buildIndex != 0) return;
        _isFinishEntry = false;
        _playerInfoData.ResetDeviceInfos();
        _playerSelectTeamTypes = new List<TeamType>();
        DisplayEntryWindow(true);
        for (int i = 0; i < _playerEntryPanels.Count; i++)
        {
            _playerSelectTeamTypes.Add(TeamType.None);
            _playerEntryPanels[i].Initialize(i);
            _playerEntryPanels[i].SetReady(false);
            _playerEntryPanels[i].DisplayControllerImage(false);
            _playerEntryPanels[i].ChangeControllerColer(TeamType.Red, false);
            _playerEntryPanels[i].ChangeControllerColer(TeamType.Blue, false);
        }

        //イベントの登録
        _inputAction = new InputAction("AnyButton", InputActionType.Button, InputParam.AnyButtonPath);
        _inputAction.Enable();
        _inputAction.performed += OnJoinPlayer;
    }

    public void SetCloseEntryPanelAction(Action closeEntryPanelAction)
    {
        _closeEntryPanelAction = closeEntryPanelAction;
    }

    public bool IsMaxTeamPlayers(TeamType teamType)
    {
        int teamCount = 0;
        for (int i = 0; i < _playerSelectTeamTypes.Count; i++)
        {
            Debug.Log($"CurrentTeamType => Player{i}:{_playerSelectTeamTypes[i]}");
            if (_playerEntryPanels[i].IsReady == true && _playerSelectTeamTypes[i] == teamType)
            {
                teamCount++;
            }
        }
        return teamCount >= 2;
    }

    public void SetPlayerEntryTeam(int playerIndex, TeamType teamType)
    {
        if (playerIndex < 0 || playerIndex >= _playerSelectTeamTypes.Count) return;
        TeamType currentTeamType = _playerSelectTeamTypes[playerIndex];
        _playerSelectTeamTypes[playerIndex] = teamType;

        bool isMaxTeamPlayers = IsMaxTeamPlayers(teamType);
        foreach (var panel in _playerEntryPanels)
        {
            if (_playerSelectTeamTypes[playerIndex] == TeamType.None) panel.ChangeControllerColer(currentTeamType, isMaxTeamPlayers);
            else panel.ChangeControllerColer(teamType, isMaxTeamPlayers);
        }
    }

    public async void CheckReady()
    {
        bool allReady = true;
        for (int i = 0; i < _playerEntryPanels.Count; i++)
        {
            if (_playerEntryPanels[i].IsReady == false)
            {
                allReady = false;
                break;
            }
        }
        _isAllReady = allReady;
        if(_isAllReady == true)
        {
            //全員準備完了時の処理
            List<UniTask> tasks = new List<UniTask>();
            foreach (var panel in _playerEntryPanels)
            {
                tasks.Add(panel.ChangeSizeControllerAnim());
            }
            //TODO:全員準備完了時のSE
            await UniTask.WhenAll(tasks);
        }
    }

    public async void FinishEntry()
    {
        Debug.Log("Finish Entry Player!");
        _isFinishEntry = true;
        SetPlayerSelectTeam();
        if (IsStartGame == true)
        {
            //ゲーム開始処理
            await FadeService.Instance.DoFade(false, _fadeCts.Token);
            DisplayEntryWindow(false);
            RemoveEvent();
            SceneManager.LoadScene("CharaSelectTestScene");
            return;
        }
        DisplayEntryWindow(false);
        await UniTask.Yield();
        _closeEntryPanelAction?.Invoke();
    }

    public void DisplayEntryWindow(bool isDisplay)
    {
        if (SceneManager.GetActiveScene().buildIndex != 0) return;
        _entryWindowCanvasGroup.alpha = isDisplay ? 1 : 0;
        _entryWindowCanvasGroup.interactable = isDisplay;
        _entryWindowCanvasGroup.blocksRaycasts = isDisplay;
        if (isDisplay == true)
        {
            SelectBGAnim();
            _inputAction?.Enable();
        }
        else
        {
            RemoveEvent();
        }
    }

    private async void SelectBGAnim()
    {
        _cts = new CancellationTokenSource();

        try
        {
            await LMotion.Create(1f, 0f, _pressAnyKeyTextAnimDuration)
            .WithEase(Ease.Linear)
            .WithLoops(-1, LoopType.Yoyo)
            .Bind(alpha =>
            {
                _pressAnyKeyTextGroup.alpha = alpha;
            }).ToUniTask(_cts.Token);
        }
        catch
        {
            _pressAnyKeyTextGroup.alpha = 1f;
        }
    }

    /// <summary>
    /// 参加プレイヤーのデバイス情報登録
    /// </summary>
    /// <param name="context">InputActionのコールバックコンテキスト</param>
    public void OnJoinPlayer(InputAction.CallbackContext context)
    {
        if (_playerInfoData.IsMaxPlayers() == true) return;

        if (_playerInfoData.IsSameController(context.control.device) == true)
        {
            UnityEngine.Debug.Log(context.control.device.name);
            return;
        }

        int playerIndex = _playerInfoData.SetPlayerDevice(context.control.device);

        GeneratePlayerInput(context.control.device, playerIndex);
    }

    private void SetPlayerSelectTeam()
    {
        for (int i = 0; i < _playerEntryPanels.Count; i++)
        {
            PlayerSelectData playerSelectData = new PlayerSelectData();
            playerSelectData.TeamType = _playerSelectTeamTypes[i];
            _playerInfoData.SetPlayerData(i, playerSelectData);
        }
    }

    private void GeneratePlayerInput(InputDevice inputDevice, int playerIndex)
    {
        PlayerInput player = PlayerInput.Instantiate
            (prefab: _playerPrefab.gameObject
                                    , pairWithDevice: inputDevice
                                    , playerIndex: playerIndex);

        UnityEngine.Debug.Log($"GeneratePlayerInput: Player {playerIndex + 1}, Device: {inputDevice.name}");
        player.transform.SetParent(_playerEntryPanels[playerIndex].transform, false);
        _playerEntryPanels[playerIndex].SetPlayerInput(player);
    }

    public void RemovePlayer(int playerIndex)
    {
        UnityEngine.Debug.Log("RemovePlayer");
        _playerInfoData.DeviceInfos[playerIndex].Device = null;
    }

    private void RemoveEvent()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;
        //イベントの解除
        if (_inputAction == null) return;
        _inputAction.performed -= OnJoinPlayer;
    }
}
