using Cysharp.Threading.Tasks;
using LitMotion;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

public class ControlView : MonoBehaviour
{
    [SerializeField] private CanvasGroup _controlCanvasGroup;
    [SerializeField] private RectTransform _controlViewRect;

    [Serializable]
    public class ControlContentGroup
    {
        public RectTransform RectTransform;
        public TutorialContent TutorialContent;
    }
    [SerializeField] private List<ControlContentGroup> _controlContents = new List<ControlContentGroup>();

    [SerializeField] private float _scrollContentWidth;
    [SerializeField] private float _scrollDuration;
    private bool _isAnim = false;
    public bool IsAnim => _isAnim;
    private CancellationTokenSource _cts = new();
    private Func<MenuType, int, MenuInfo> _getMenuInfoAction;

    public void Initialize(Func<MenuType, int, MenuInfo> getMenuInfoAction, Action addLoopCount = null)
    {
        _getMenuInfoAction = getMenuInfoAction;
        for (int i = 0; i < _controlContents.Count; i++)
        {
            var menuInfo = _getMenuInfoAction?.Invoke(MenuType.Control, i);
            _controlContents[i].TutorialContent.Initialize(menuInfo.VideoClip, addLoopCount);//動画の設定
            _controlContents[i].TutorialContent.SetExplanationImage(menuInfo.Sprite);//画像の設定
            _controlContents[i].TutorialContent.SetTutorialText(menuInfo.InfoText);//テキストの設定
        }
    }

    public void DisplayControl(bool isDisplay)
    {
        if (isDisplay)
        {   
            _controlViewRect.localPosition = new Vector2(_controlViewRect.localPosition.x, _controlViewRect.localPosition.y);
            _controlContents[0].TutorialContent.PlayVideo();
        }
        _controlCanvasGroup.alpha = isDisplay ? 1 : 0;
    }

    public async UniTask ScrollContent(bool isRight)
    {
        if (_controlContents.Count <= 1) return;
        _isAnim = true;
        _controlContents[0].TutorialContent.ResetVideo();

        if (isRight == false) _controlContents[_controlContents.Count - 1].RectTransform.localPosition -= new Vector3(_scrollContentWidth * _controlContents.Count, 0);//一番右のコンテンツを左へ

        Vector2 pos = _controlViewRect.localPosition;
        Vector2 start = pos;
        Vector2 end = isRight ? new Vector2(pos.x - _scrollContentWidth, pos.y) : new Vector2(pos.x + _scrollContentWidth, pos.y);
        _cts = new CancellationTokenSource();
        await MoveAnim(start, end, _scrollDuration, _controlViewRect, Ease.Linear);//スクロールアニメーション

        //アニメーション後の配置調整
        if (isRight == false)
        {
            _controlContents.Insert(0, _controlContents[_controlContents.Count - 1]);
            _controlContents.RemoveAt(_controlContents.Count - 1);
            _controlContents[0].RectTransform.SetAsFirstSibling();
        }
        else
        {
            _controlContents.Add(_controlContents[0]);
            _controlContents.RemoveAt(0);
            _controlContents[_controlContents.Count - 1].RectTransform.SetAsLastSibling();
            _controlContents[_controlContents.Count - 1].RectTransform.localPosition += new Vector3(_scrollContentWidth * _controlContents.Count, 0);
        }

        _controlContents[0].TutorialContent.PlayVideo();
        _isAnim = false;
    }

    public void ResetVideo()
    {
        foreach (var content in _controlContents) content.TutorialContent.ResetVideo();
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
