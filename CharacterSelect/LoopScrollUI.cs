using Assets.MAIN.Common.Scripts.Domain;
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

public class LoopScrollUI : MonoBehaviour
{
    [SerializeField] private CanvasGroup _readyCanvasGroup;
    [SerializeField] private TextMeshProUGUI _playerNumberText;
    [Header("キャラ")]
    [SerializeField] private RectTransform _characterSelect;
    [Serializable] 
    public class CharacterContent
    {
        public CharacterType CharacterType;
        public Image CharacterImage;
    }
    [SerializeField] private List<CharacterContent> _characterContent = new List<CharacterContent>();
    [SerializeField] private Color _characterColorOffset = new Color(0.5f, 0.5f, 0.5f, 1f);
    [SerializeField] private float _characterAnimDuration = 0.5f;
    [SerializeField] private float _characterWidth = 400f;
    [SerializeField] private CanvasGroup _characterAllowGroup;
    [SerializeField] private CanvasGroup _lightLeft;
    [SerializeField] private CanvasGroup _lightRight;
    [SerializeField] private List<RectTransform> _characterAllows;
    [SerializeField] private Vector2 _characterAllowSizeOffset = new Vector2(0.3f, 0.3f);

    [Header("スキル")]
    [SerializeField] private RectTransform _skillSelect;
    [Serializable]
    public class SkillContent
    {
        public Image SkillPanel;
        public Image SkillIcon;
    }
    [SerializeField] private List<SkillContent> _skillContents = new List<SkillContent>();
    [SerializeField] private float _skillMoveDuration = 0.5f;
    [SerializeField] private float _skillPosOffsetY = 100f;
    [SerializeField] private Color _skillColorOffset = new Color(0.35f, 0.35f, 0.35f, 1f);
    [SerializeField] private Vector2 _skillSizeOffset = new Vector2(0.5f, 0.5f);
    [SerializeField] private CanvasGroup _skillAllowGroup;

    [Header("スキル詳細パネル")]
    [SerializeField] private RectTransform _detailPanelRect;
    [SerializeField] private SkillDetailPanel _skillDetailPanel;
    [SerializeField] private float _detailPanelChangeSizeDuration = 0.2f;
    [SerializeField] private float _detailPanelOffsetSizeY = 560f;
    private bool _isDisplayDetail = false;

    private CharacterSelectManager _characterSelectManager;
    private PlayerInput _playerInput;

    private TeamType _teamType;
    private CharacterType _currentCharacterType;
    private SkillType _currentSkillType;
    [SerializeField] private SelectPhase _currentPhase;
    public SelectPhase CurrentPhase => _currentPhase;
    private int _playerIndex;
    private bool _isMoving = false;
    private const int CHARACTER_TYPE_COUNT = 2;
    private CancellationTokenSource _cts;

    public void Initialize(int playerIndex, TeamType teamType, PlayerInput playerInput)
    {
        // 初期化
        _readyCanvasGroup.alpha = 0f;
        _isMoving = false;
        _isDisplayDetail = false;
        _playerIndex = playerIndex;
        _characterSelectManager = CharacterSelectManager.Instance;
        _playerInput = playerInput;
        _teamType = teamType;
        _playerNumberText.text = $"{_playerIndex + 1}P";
        _detailPanelRect.sizeDelta = new Vector2(_detailPanelRect.sizeDelta.x, 0f);

        _currentPhase = SelectPhase.CharacterSelect;
        _currentCharacterType = (CharacterType)(((int)_teamType - 1) * CHARACTER_TYPE_COUNT + 1);
        _currentSkillType = SkillType.None + 1;
        _skillDetailPanel.DisplayDetailPanel(false);
        _skillDetailPanel.SetSkill(_characterSelectManager.GetSkillDetail(_currentSkillType));

        //アイテムのサイズを初期化
        for (int i = 0; i < _skillContents.Count; i++)
        {
            _skillContents[i].SkillPanel.rectTransform.localScale = _skillSizeOffset;
        }
        _skillContents[1].SkillPanel.rectTransform.localScale = Vector2.one;
        _skillContents[1].SkillPanel.color = _skillColorOffset;
        _skillContents[1].SkillIcon.color = _skillColorOffset;
        _characterAllowGroup.alpha = 1f;
        _skillAllowGroup.alpha = 0f;
        _lightLeft.alpha = 0f;
        _lightRight.alpha = 0f;

        // InputActionのイベント登録
        _playerInput.actions[InputParam.MOVE].performed += OnMove;
        _playerInput.actions[InputParam.SELECT].performed += OnSelect;
        _playerInput.actions[InputParam.CANCEL].performed += OnCancel;
        _playerInput.actions[InputParam.DETAIL].performed += OnDisplayDetail;
    }

    #region SlideAnim
    private async UniTask SlideSkill(int direction)
    {
        if (_isMoving == true) return;
        _isMoving = true;
        _skillAllowGroup.alpha = 0f;

        if (direction > 0)
        {//下のコンテンツを上に
            _skillContents[_skillContents.Count - 1].SkillPanel.rectTransform.localPosition += new Vector3(0, _skillPosOffsetY * _skillContents.Count, 0);
            ChangeSelect(false);
        }
        else ChangeSelect(true);

        Vector2 start = new Vector2(0, _skillSelect.localPosition.y);
        Vector2 end = new Vector2(0, start.y + (-direction * _skillPosOffsetY));

        int startCollectionIndex = 1;
        int targetCollectionIndex = startCollectionIndex - direction;

        List<UniTask> tasks = new List<UniTask>();
        _cts = new CancellationTokenSource();
        tasks.Add(MoveAnim(start, end, _skillMoveDuration, _skillSelect, Ease.OutCubic));
        tasks.Add(ChangeSizeAnim(Vector2.one, _skillSizeOffset, _skillMoveDuration, _skillContents[startCollectionIndex].SkillPanel.rectTransform, Ease.OutCubic));
        tasks.Add(ChangeSizeAnim(_skillSizeOffset, Vector2.one, _skillMoveDuration, _skillContents[targetCollectionIndex].SkillPanel.rectTransform, Ease.OutCubic));
        tasks.Add(ChangeColorAnim(Color.white, _skillColorOffset, _skillMoveDuration, _skillContents[startCollectionIndex].SkillPanel, Ease.OutCubic));
        tasks.Add(ChangeColorAnim(_skillColorOffset, Color.white, _skillMoveDuration, _skillContents[targetCollectionIndex].SkillPanel, Ease.OutCubic));
        tasks.Add(ChangeColorAnim(Color.white, _skillColorOffset, _skillMoveDuration, _skillContents[startCollectionIndex].SkillIcon, Ease.OutCubic));
        tasks.Add(ChangeColorAnim(_skillColorOffset, Color.white, _skillMoveDuration, _skillContents[targetCollectionIndex].SkillIcon, Ease.OutCubic));
        await UniTask.WhenAll(tasks);

        // スライド後のリスト内のアイテムの順序を更新
        if (direction > 0)
        {
            _skillContents.Insert(0, _skillContents[_skillContents.Count - 1]);
            _skillContents.RemoveAt(_skillContents.Count - 1);
            _skillContents[0].SkillPanel.rectTransform.SetAsFirstSibling();
        }
        else
        {
            _skillContents.Add(_skillContents[0]);
            _skillContents.RemoveAt(0);
            _skillContents[_skillContents.Count - 1].SkillPanel.rectTransform.SetAsLastSibling();
            _skillContents[_skillContents.Count - 1].SkillPanel.rectTransform.localPosition -= new Vector3(0, _skillPosOffsetY * _skillContents.Count, 0);
        }

        //TODO:選択中スキル毎に表示するクリップ変更
        _skillDetailPanel.SetSkill(_characterSelectManager.GetSkillDetail(_currentSkillType));
        if(_isDisplayDetail == true) _skillDetailPanel.PlayVideo();

        _isMoving = false;
        _skillAllowGroup.alpha = 1f;
    }

    private async UniTask SlideCharacter(int direction)
    {
        if (_isMoving == true) return;
        _isMoving = true;

        RectTransform allowAnimTarget;

        if (direction < 0)
        {//右のコンテンツを左に
            _characterContent[_characterContent.Count - 1].CharacterImage.rectTransform.localPosition -= new Vector3(_characterWidth * _characterContent.Count, 0, 0);
            ChangeSelect(false);
            allowAnimTarget = _characterAllows[0]; //左の矢印がアニメーション
        }
        else
        {
            ChangeSelect(true);
            allowAnimTarget = _characterAllows[1]; //右の矢印がアニメーション
        }

        Vector2 start = new Vector2(_characterSelect.localPosition.x, 0);
        Vector2 end = new Vector2(start.x + (-direction * _characterWidth), 0);

        List<UniTask> tasks = new List<UniTask>();
        _cts = new CancellationTokenSource();
        tasks.Add(MoveAnim(start, end, _characterAnimDuration, _characterSelect, Ease.OutCirc));
        tasks.Add(UniTask.Create(async () =>
        {
            await ChangeSizeAnim(Vector2.one, _characterAllowSizeOffset, _characterAnimDuration / 3, allowAnimTarget, Ease.Linear);
            await ChangeSizeAnim(_characterAllowSizeOffset, Vector2.one, _characterAnimDuration / 3, allowAnimTarget, Ease.Linear);
        }));
        await UniTask.WhenAll(tasks);

        // スライド後のリスト内のアイテムの順序を更新
        if (direction < 0)
        {
            _characterContent.Insert(0, _characterContent[_characterContent.Count - 1]);
            _characterContent.RemoveAt(_characterContent.Count - 1);
            _characterContent[0].CharacterImage.rectTransform.SetAsFirstSibling();
        }
        else
        {
            _characterContent.Add(_characterContent[0]);
            _characterContent.RemoveAt(0);
            _characterContent[_characterContent.Count - 1].CharacterImage.rectTransform.SetAsLastSibling();
            _characterContent[_characterContent.Count - 1].CharacterImage.rectTransform.localPosition += new Vector3(_characterWidth * _characterContent.Count, 0, 0);
        }

        _isMoving = false;
    }

    private async UniTask SlideSkillDetailPanel(bool isDisplay)
    {
        if (_isMoving == true) return;
        _isMoving = true;

        if (isDisplay)
        {
            SoundService.Instance.PlaySE(SEType.WindowOpen);
            _skillDetailPanel.DisplayDetailPanel(true);
        }
        else
        {
            SoundService.Instance.PlaySE(SEType.WindowClose);
            await _skillDetailPanel.FadeDetailContent(false);
        }

        Vector2 panelSize = _detailPanelRect.sizeDelta;
        Vector2 end = isDisplay ? new Vector2(panelSize.x, _detailPanelOffsetSizeY) : new Vector2(panelSize.x, 0);
        _cts = new CancellationTokenSource();
        await ChangeSizeDeltaAnim(panelSize, end, _detailPanelChangeSizeDuration, _detailPanelRect, Ease.Linear);

        if (isDisplay)
        {
            await _skillDetailPanel.FadeDetailContent(true);
            _skillDetailPanel.PlayVideo();
        }
        else _skillDetailPanel.DisplayDetailPanel(false);

        _isMoving = false;
        _isDisplayDetail = isDisplay;
    }
    #endregion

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

    private async UniTask ChangeSizeDeltaAnim(Vector2 start, Vector2 end, float duration, RectTransform target, Ease ease)
    {
        try
        {
            await LMotion.Create(start, end, duration)
                .WithEase(ease)
                .Bind(size =>
                {
                    target.sizeDelta = new Vector3(size.x, size.y, 1f);
                }).ToUniTask(_cts.Token);
            target.sizeDelta = end;
        }
        catch
        {
            target.sizeDelta = end;
        }
    }

    private async UniTask ChangeColorAnim(Color start, Color end, float duration, Image target, Ease ease)
    {
        try
        {
            await LMotion.Create(start, end, duration)
                .WithEase(ease)
                .Bind(color =>
                {
                    target.color = color;
                }).ToUniTask(_cts.Token);
            target.color = end;
        }
        catch
        {
            target.color = end;
        }
    }
    #endregion

    private void ChangeSelect(bool isNext)
    {
        if (_currentPhase == SelectPhase.Ready) return;

        SoundService.Instance.PlaySE(SEType.Select);

        if (_currentPhase == SelectPhase.CharacterSelect)
        {
            int startIndex = ((int)_teamType - 1) * CHARACTER_TYPE_COUNT + 1;
            int endIndex = startIndex + CHARACTER_TYPE_COUNT - 1;

            int currentIndex = (int)_currentCharacterType;

            if (isNext)
            {
                currentIndex++;
                if (currentIndex > endIndex) currentIndex = startIndex;
            }
            else
            {
                currentIndex--;
                if (currentIndex < startIndex) currentIndex = endIndex;
            }

            _currentCharacterType = (CharacterType)currentIndex;
        }
        else if (_currentPhase == SelectPhase.SkillSelect)
        {
            if (isNext && _currentSkillType == SkillType.Max - 1) _currentSkillType = SkillType.None + 1;
            else if (!isNext && _currentSkillType == SkillType.None + 1) _currentSkillType = SkillType.Max - 1;
            else if (isNext) _currentSkillType++;
            else _currentSkillType--;
        }
    }

    public void ChangePhase(bool isNext)
    {
        if (_isMoving == true) return;

        if (isNext)
        {
            if (_currentPhase == SelectPhase.Ready) return;
            _currentPhase++;
            SoundService.Instance.PlaySE(SEType.Decision);
        }
        else
        {
            if (_currentPhase == SelectPhase.CharacterSelect) return;
            _currentPhase--;
            SoundService.Instance.PlaySE(SEType.Back);
        }

        //キャラクターフェーズになったらキャラクターの矢印を表示する。キャラクターを選択したらライトを点灯させる
        _characterAllowGroup.alpha = _currentPhase == SelectPhase.CharacterSelect ? 1f : 0f;
        _lightLeft.alpha = _currentPhase == SelectPhase.CharacterSelect ? 0f : 1f;
        _lightRight.alpha = _currentPhase == SelectPhase.CharacterSelect ? 0f : 1f;

        //スキルフェーズになったらスキルの矢印を表示。真ん中のカーソルに合っているSkillの色を白に戻す
        _skillAllowGroup.alpha = _currentPhase == SelectPhase.SkillSelect ? 1f : 0f;
        _skillContents[1].SkillPanel.color = _currentPhase == SelectPhase.SkillSelect ? Color.white : _skillColorOffset;
        _skillContents[1].SkillIcon.color = _currentPhase == SelectPhase.SkillSelect ? Color.white : _skillColorOffset;

        //準備完了を選択したらReadyの文字を表示する
        _readyCanvasGroup.alpha = _currentPhase == SelectPhase.Ready ? 1f : 0f;
        if(_currentPhase == SelectPhase.Ready) _characterSelectManager.OnSelectReady();
    }

    public void ChangeCharacterColor(CharacterType characterType, bool isGrayOut)
    {
        if (isGrayOut == true)
        {
            if (_currentPhase != SelectPhase.CharacterSelect && _currentCharacterType == characterType) return;
            CharacterContent characterContent = _characterContent.FirstOrDefault(x => x.CharacterType == characterType);
            if (characterContent != null) characterContent.CharacterImage.color = _characterColorOffset;
        }
        else
        {
            CharacterContent characterContent = _characterContent.FirstOrDefault(x => x.CharacterType == characterType);
            if (characterContent != null) characterContent.CharacterImage.color = Color.white;
        }
    }

    #region InputActions
    private void OnMove(InputAction.CallbackContext context)
    {
        if (context.performed == false || _isMoving == true) return;
        Vector2 input = context.ReadValue<Vector2>();

        if (_currentPhase == SelectPhase.CharacterSelect)
        {
            if (input.x > 0.5f) SlideCharacter(1).Forget();
            else if (input.x < -0.5f) SlideCharacter(-1).Forget();
        }
        else if (_currentPhase == SelectPhase.SkillSelect)
        {
            if (input.y > 0.5f) SlideSkill(1).Forget();
            else if (input.y < -0.5f) SlideSkill(-1).Forget();
        }
    }

    private void OnSelect(InputAction.CallbackContext context)
    {
        if (context.performed == false) return;
        if (_isMoving == true) return;
        if (_isDisplayDetail == true) return;

        switch (_currentPhase)
        {
            case SelectPhase.CharacterSelect:
                _characterSelectManager.OnSelectCharacter(_playerIndex, _currentCharacterType);
                break;
            case SelectPhase.SkillSelect:
                _characterSelectManager.OnSelectSkill(_playerIndex, _currentSkillType);
                break;
            case SelectPhase.Ready:
                Debug.Log(_characterSelectManager.IsWaitStart);
                if (_characterSelectManager.IsWaitStart) _characterSelectManager.OnSelectReady();
                break;
            default:
                break;
        }
    }

    private void OnCancel(InputAction.CallbackContext context)
    {
        if (context.performed == false || _isMoving == true) return;

        if (_characterSelectManager.IsWaitStart == true) _characterSelectManager.OnCancelReady();

        _characterSelectManager.OnCancelSelect(_playerIndex, _currentPhase);
    }

    private void OnDisplayDetail(InputAction.CallbackContext context)
    {
        if (context.performed == false || _isMoving == true || _currentPhase == SelectPhase.Ready) return;

        if (_isDisplayDetail == true) _skillDetailPanel.StopVideo();

        SlideSkillDetailPanel(!_isDisplayDetail).Forget();
    }
    #endregion

    private void OnDestroy()
    {
        if (_playerInput == null) return;
        // InputActionのイベント解除
        _playerInput.actions[InputParam.MOVE].performed -= OnMove;
        _playerInput.actions[InputParam.SELECT].performed -= OnSelect;
        _playerInput.actions[InputParam.CANCEL].performed -= OnCancel;
        _playerInput.actions[InputParam.DETAIL].performed -= OnDisplayDetail;
    }
}