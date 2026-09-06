using Assets.MAIN.Common.Scripts.Domain;
using CharacterTypeEnums;
using Cysharp.Threading.Tasks;
using LitMotion;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CharacterSelectManager : Singleton<CharacterSelectManager>
{
    [SerializeField] private PlayerDeviceInfoData _playerDeviceInfoData;
    [SerializeField] private SkillDetailInfo _skillDetailInfo;
    [SerializeField] private List<LoopScrollUI> _loopScrollUIs = new List<LoopScrollUI>();
    [SerializeField] private PlayerInput _playerPrefab;
    [SerializeField] private Transform _playerParent;

    [SerializeField] private CanvasGroup _countDownCanvasGroup;
    [SerializeField] private TextMeshProUGUI _countText;
    [SerializeField] private Vector2 _textSizeOffset;
    private const int START_COUNT = 3;
    private CancellationTokenSource _cts = new();

    private bool _isWaitStart = false;
    public bool IsWaitStart => _isWaitStart;
    private bool _isStart = false;

    public class CharaSelectData
    {
        public PlayerSelectData PlayerSelectData;
        public LoopScrollUI LoopScrollUI;
        public int PlayerIndex;
    }
    private List<CharaSelectData> _playerSelectData = new List<CharaSelectData>();

    protected override void Awake()
    {
        Initialize();
        FadeService.Instance.Initialize();
        FadeService.Instance.DoFade(true, _cts.Token).Forget();
    }

    public void Initialize()
    {
        SoundService.Instance.PlayBGM(BGMType.CharaSelect).Forget();
        _isWaitStart = false;
        _isStart = false;
        GeneratePlayer();
    }

    private void GeneratePlayer()
    {
        Dictionary<int, LoopScrollUI> genaratePlayers = new Dictionary<int, LoopScrollUI>();
        int genarateCountRed = 0;
        int generateCountBlue = 0;
        for (int i = 0; i < _loopScrollUIs.Count; i++)
        {
            if (_playerDeviceInfoData.IsPlayerJoined(i) == false) break;
            PlayerSelectData playerSelectData = _playerDeviceInfoData.GetPlayerData(i);
            playerSelectData.CharacterType = CharacterType.None;
            playerSelectData.SkillType = SkillType.None;
            _playerDeviceInfoData.SetPlayerData(i, playerSelectData);
            if (playerSelectData.TeamType == TeamType.Red)
            {
                genaratePlayers.Add(i, _loopScrollUIs[genarateCountRed]);
                genarateCountRed++;
            }
            else if (playerSelectData.TeamType == TeamType.Blue)
            {
                genaratePlayers.Add(i, _loopScrollUIs[generateCountBlue + 2]);
                generateCountBlue++;
            }
        }

        for (int i = 0; i < genaratePlayers.Count; i++)
        {
            CharaSelectData charaSelectData = new CharaSelectData
            {
                PlayerSelectData = _playerDeviceInfoData.GetPlayerData(i),
                LoopScrollUI = genaratePlayers[i],
                PlayerIndex = i
            };
            _playerSelectData.Add(charaSelectData);

            PlayerInput player = PlayerInput.Instantiate
            (
                prefab: _playerPrefab.gameObject,
                pairWithDevice: _playerDeviceInfoData.GetPlayerDevice(i),
                playerIndex: i
            );

            genaratePlayers[i].Initialize(i, charaSelectData.PlayerSelectData.TeamType, player);
            player.transform.SetParent(_playerParent);
        }
    }

    public SkillDetail GetSkillDetail(SkillType skillType) => _skillDetailInfo.GetSkillDetail(skillType);

    public void OnSelectCharacter(int playerIndex, CharacterType characterType)
    {
        Debug.Log("SelectCharacter");
        //同じチームのプレイヤーが同じキャラクターを選択していないか確認
        var data = _playerSelectData.FirstOrDefault(x => x.PlayerSelectData.TeamType == _playerSelectData[playerIndex].PlayerSelectData.TeamType && x.PlayerIndex != playerIndex);
        if (data != null && data.PlayerSelectData.CharacterType == characterType) return;
        Debug.Log("重複チェック完了");
        _playerSelectData[playerIndex].PlayerSelectData.CharacterType = characterType;
        _playerSelectData[playerIndex].LoopScrollUI.ChangePhase(true);
        _loopScrollUIs.ForEach(x => x.ChangeCharacterColor(characterType, true));
        Debug.Log("フェーズ変更");
    }

    public void OnSelectSkill(int playerIndex, SkillType skillType)
    {
        _playerSelectData[playerIndex].PlayerSelectData.SkillType = skillType;
        _playerSelectData[playerIndex].LoopScrollUI.ChangePhase(true);
    }

    public async void OnSelectReady()
    {
        if (_isStart) return;

        if (_isWaitStart == true)
        {
            _cts?.Cancel();
            StartGame();
            return;
        }

        bool isAllReady = true;
        for (int i = 0; i < _loopScrollUIs.Count; i++)
        {
            if (_loopScrollUIs[i].CurrentPhase != SelectPhase.Ready)
            {
                isAllReady = false;
                break;
            }
        }
        if (isAllReady)
        {
            _countDownCanvasGroup.alpha = 1f;
            _isWaitStart = true;
            await CountDownAnim();
        }
    }

    public void OnCancelReady()
    {
        SoundService.Instance.PlaySE(SEType.Back);
        _cts?.Cancel();
        _isWaitStart = false;
        _countDownCanvasGroup.alpha = 0f;
    }

    private async UniTask CountDownAnim()
    {
        _cts = new CancellationTokenSource();
        try
        {
            for (int i = 0; i < START_COUNT; i++)
            {
                SoundService.Instance.PlaySE(SEType.Count);
                await LMotion.Create(_textSizeOffset, Vector2.one, 1f)
                    .WithEase(Ease.OutQuint)
                    .Bind(size =>
                    {
                        _countText.text = (START_COUNT - i).ToString();
                        _countText.rectTransform.localScale = new Vector3(size.x, size.y, 1f);
                    }).ToUniTask(cancellationToken: _cts.Token);
                _countText.rectTransform.localScale = Vector2.one;
            }
            StartGame();
            SoundService.Instance.PlaySE(SEType.Start);
        }
        catch
        {

        }
    }

    private async void StartGame()
    {
        if (_isStart == true) return;
        _isStart = true;
        SetCharaSelectData();
        //シーン遷移
        _cts = new CancellationTokenSource();
        await FadeService.Instance.DoFade(false, _cts.Token);
        SceneManager.LoadScene("MainGameScene");
    }

    public void OnCancelSelect(int playerIndex, SelectPhase selectPhase)
    {
        switch (selectPhase)
        {
            case SelectPhase.CharacterSelect:
                break;
            case SelectPhase.SkillSelect:
                _loopScrollUIs.ForEach(x => x.ChangeCharacterColor(_playerSelectData[playerIndex].PlayerSelectData.CharacterType, false));
                _playerSelectData[playerIndex].PlayerSelectData.CharacterType = CharacterType.None;
                _playerSelectData[playerIndex].LoopScrollUI.ChangePhase(false);
                break;
            case SelectPhase.Ready:
                _playerSelectData[playerIndex].PlayerSelectData.SkillType = SkillType.None;
                _playerSelectData[playerIndex].LoopScrollUI.ChangePhase(false);
                break;
            default:
                break;
        }
    }

    private void SetCharaSelectData()
    {
        for (int i = 0; i < _playerSelectData.Count; i++)
        {
            _playerDeviceInfoData.SetPlayerData(_playerSelectData[i].PlayerIndex, _playerSelectData[i].PlayerSelectData);
        }
    }
}
