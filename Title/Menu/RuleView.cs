using Cysharp.Threading.Tasks;
using LitMotion;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class RuleView : MonoBehaviour
{
    [SerializeField] private CanvasGroup _ruleCanvasGroup;
    [SerializeField] private RectTransform _ruleViewRect;

    [Serializable]
    public class RuleContentGroup
    {
        public RectTransform RectTransform;
        public RuleContent RuleContent;
    }
    [SerializeField] private List<RuleContentGroup> _ruleContents = new List<RuleContentGroup>();

    [SerializeField] private float _scrollContentWidth;
    [SerializeField] private float _scrollDuration;
    private bool _isAnim = false;
    public bool IsAnim => _isAnim;
    private CancellationTokenSource _cts = new();
    private Func<MenuType, int, MenuInfo> _getMenuInfoAction;

    public void Initialize(Func<MenuType, int, MenuInfo> getMenuInfoAction, Action addLoopCount = null)
    {
        _getMenuInfoAction = getMenuInfoAction;
        for (int i = 0; i < _ruleContents.Count; i++)
        {
            var menuInfo = _getMenuInfoAction?.Invoke(MenuType.Rule, i);
            _ruleContents[i].RuleContent.Initialize(menuInfo.VideoClip, addLoopCount);//動画の設定
            _ruleContents[i].RuleContent.SetRuleText(menuInfo.InfoText);//テキストの設定
        }
    }

    public void DisplayRule(bool isDisplay)
    {
        if (isDisplay)
        {
            _ruleViewRect.localPosition = new Vector2(_ruleViewRect.localPosition.x, _ruleViewRect.localPosition.y);
            _ruleContents[0].RuleContent.PlayVideo();
        }
        _ruleCanvasGroup.alpha = isDisplay ? 1 : 0;
    }

    public async UniTask ScrollContent(bool isRight)
    {
        if (_ruleContents.Count <= 1) return;
        _isAnim = true;
        _ruleContents[0].RuleContent.ResetVideo();

        if (isRight == false) _ruleContents[_ruleContents.Count - 1].RectTransform.localPosition -= new Vector3(_scrollContentWidth * _ruleContents.Count, 0);//一番右のコンテンツを左へ

        Vector2 pos = _ruleViewRect.localPosition;
        Vector2 start = pos;
        Vector2 end = isRight ? new Vector2(pos.x - _scrollContentWidth, pos.y) : new Vector2(pos.x + _scrollContentWidth, pos.y);
        _cts = new CancellationTokenSource();
        await MoveAnim(start, end, _scrollDuration, _ruleViewRect, Ease.Linear);//スクロールアニメーション

        //アニメーション後の配置調整
        if (isRight == false)
        {
            _ruleContents.Insert(0, _ruleContents[_ruleContents.Count - 1]);
            _ruleContents.RemoveAt(_ruleContents.Count - 1);
            _ruleContents[0].RectTransform.SetAsFirstSibling();
        }
        else
        {
            _ruleContents.Add(_ruleContents[0]);
            _ruleContents.RemoveAt(0);
            _ruleContents[_ruleContents.Count - 1].RectTransform.SetAsLastSibling();
            _ruleContents[_ruleContents.Count - 1].RectTransform.localPosition += new Vector3(_scrollContentWidth * _ruleContents.Count, 0);
        }

        _ruleContents[0].RuleContent.PlayVideo();
        _isAnim = false;
    }

    public void ResetVideo()
    {
        foreach (var content in _ruleContents) content.RuleContent.ResetVideo();
    }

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
}
