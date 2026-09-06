using Cysharp.Threading.Tasks;
using LitMotion;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using static UnityEngine.GraphicsBuffer;

public class SkillDetailPanel : MonoBehaviour
{
    [SerializeField] private CanvasGroup _detailPanel;
    [SerializeField] private VideoPlayer _videoPlayer;
    [SerializeField] private RawImage _skillVideoPanel;
    [SerializeField] private RenderTexture _skillVideoTexture;
    [SerializeField] private TextMeshProUGUI _skillName;
    [SerializeField] private TextMeshProUGUI _skillDescription;
    [SerializeField] private CanvasGroup _detailContentGroup;
    [SerializeField] private float _contentFadeDuration = 0.1f;

    private void Start()
    {
        _videoPlayer.loopPointReached += FinishPlayingVideo;
        _detailContentGroup.alpha = 0f;
    }

    public void DisplayDetailPanel(bool isDisplay)
    {
        _detailPanel.alpha = isDisplay ? 1 : 0;
    }

    public void SetSkill(SkillDetail skillDetail)
    {
        if (skillDetail.Clip == null)
        {
            _skillVideoPanel.texture = null;
        }
        else _skillVideoPanel.texture = _skillVideoTexture;
        _videoPlayer.clip = skillDetail.Clip;
        _skillName.text = skillDetail.SkillName;
        _skillDescription.text = skillDetail.SkillDescription;
    }

    public void PlayVideo()
    {
        if( _videoPlayer.clip == null ) return;
        _videoPlayer.time = 0f;
        _videoPlayer.Play();
    }

    public void StopVideo()
    {
        if (_videoPlayer.clip == null) return;
        _videoPlayer.Stop();
        _videoPlayer.clip = null;
    }

    public async UniTask FadeDetailContent(bool isFadeIn)
    {
        float endAlpha = isFadeIn ? 1f : 0f;
        await LMotion.Create(_detailContentGroup.alpha, endAlpha, _contentFadeDuration)
            .WithEase(Ease.Linear)
            .Bind(alpha =>
            {
                _detailContentGroup.alpha = alpha;
            }).ToUniTask();
        _detailContentGroup.alpha = endAlpha;
    }

    /// <summary>
    /// 動画ループ用
    /// </summary>
    private void FinishPlayingVideo(VideoPlayer vp)
    {
        PlayVideo();
    }
}
