using Assets.MAIN.Common.Scripts.Domain;
using Cysharp.Threading.Tasks;
using LitMotion;
using System;
using System.Collections.Generic;
using System.Threading;
using TMPro;
using UniRx;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR;
using ZLinq;

public class MenuView : MonoBehaviour
{
    private MenuType _currentMenuType;
    [SerializeField] private List<CanvasGroup> _menuTabs;

    [SerializeField] private CanvasGroup _menuCanvasGroup;
    [SerializeField] private CanvasGroup _menuBG;
    [SerializeField] private MenuInfoData _menuInfoData;

    [SerializeField] private RuleView _ruleView;
    [SerializeField] private ControlView _controlView;
    [SerializeField] private SoundView _soundView;
    [SerializeField] private CreditView _creditView;

    [SerializeField] private int _autoScrollIntervalCount;
    [SerializeField] private CanvasGroup _backControl;
    public int AutoScrollIntervalCount => _autoScrollIntervalCount;

    /// <summary>
    /// 初期化関数
    /// </summary>
    /// <param name="addLoopCount">動画のループ再生回数増加用Action</param>
    public async void Initialize(Action addLoopCount)
    {
        _ruleView.Initialize((menuType, index) => GetMenuInfo(menuType, index), addLoopCount);
        _controlView.Initialize((menuType, index) => GetMenuInfo(menuType, index), addLoopCount);
        _soundView.Initialize();
        _creditView.Initialize((menuType, index) => GetMenuInfo(menuType, index));

        _currentMenuType = MenuType.Rule;
        HideAllMenuTabs();
        ViewMenuTab();
        await UniTask.WaitForSeconds(1);//RenderTexture描画待機
        _ruleView.ResetVideo();
        _controlView.ResetVideo();
    }

    /// <summary>
    /// メニュー表示非表示
    /// </summary>
    /// <param name="isDisplay"></param>
    public void DisplayMenu(bool isDisplay)
    {
        _menuCanvasGroup.alpha = isDisplay ? 1 : 0;
        _menuBG.alpha = isDisplay ? 1 : 0;
    }

    private void ViewMenuTab()
    {
        _menuTabs[(int)_currentMenuType - 1].alpha = 1;
    }

    private void HideAllMenuTabs()
    {
        foreach (var tab in _menuTabs) tab.alpha = 0;
    }

    /// <summary>
    /// LRキーでメニュー表示切替
    /// </summary>
    /// <param name="menuType"></param>
    public void ChangeMenuViewGroup(MenuType menuType)
    {
        if (menuType == MenuType.None) return;
        SoundService.Instance.PlaySE(SEType.Select);

        //コンテンツ切り替え時に動画の時間リセット
        if (menuType != MenuType.Rule || menuType != MenuType.Back) _ruleView.ResetVideo();
        if (menuType != MenuType.Control) _controlView.ResetVideo();

        //コンテンツ切り替え後にコンテンツのInit
        _backControl.alpha = menuType == MenuType.Back ? 1 : 0;
        _ruleView.DisplayRule(menuType == MenuType.Rule || menuType == MenuType.Back);
        _controlView.DisplayControl(menuType == MenuType.Control);
        _soundView.DisplaySound(menuType == MenuType.Sound);
         _creditView.DisplayCredit(menuType == MenuType.Credit);

        _currentMenuType = menuType;
        HideAllMenuTabs();
        ViewMenuTab();
    }

    public MenuInfo GetMenuInfo(MenuType menuType, int index) => _menuInfoData.GetMenuInfo(menuType, index);

    #region Rule, Control
    public async void MoveContent(Vector2 input, bool isRuleScroll)
    {
        if (_ruleView.IsAnim || _controlView.IsAnim) return;
        
        if (isRuleScroll)
        {
            if (input.x > 0) await _ruleView.ScrollContent(true);
            else if (input.x < 0) await _ruleView.ScrollContent(false);
        }
        else
        {
            if (input.x > 0) await _controlView.ScrollContent(true);
            else if (input.x < 0) await _controlView.ScrollContent(false);
        }
    }
    #endregion

    #region Sound
    public void SetVolumeAnim(bool isAnim)
    {
        _soundView.SetVolumeAnim(isAnim);
    }

    public void ChangeCurrentVolumeType(AudioType audioType)
    {
        _soundView.ChangeCurrentVolumeType(audioType);
    }

    public void MoveVolumeSlider(Vector2 input, AudioType audioType)
    {
        if (_soundView.IsVolumeAnim == false) return;
        if (audioType == AudioType.None) return;
        _soundView.MoveVolumeSlider(input, audioType);
    }
    #endregion

    #region Credit
    public void MoveCreditSlider(Vector2 input)
    {
        _creditView.MoveCreditSlider(input);
    }
    #endregion
}
