using Cysharp.Threading.Tasks;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.Video;

public class RuleContent : MonoBehaviour
{
    [SerializeField] private VideoPlayer _videoPlayer;
    [SerializeField] private TextMeshProUGUI _ruleText;
    private Action _onVideoEnd;
    private bool _isVideoPlaying = false;

    public void Initialize(VideoClip videoClip, Action action)
    {
        _videoPlayer.clip = videoClip;
        _onVideoEnd = action;
        PlayVideo();
        _videoPlayer.loopPointReached += FinishPlayingVideo;
    }    

    public void PlayVideo()
    {
        _videoPlayer.Play();
        _isVideoPlaying = true;
    }

    public void ResetVideo()
    {
        PauseVideo();
        SetVideoTime();
    }

    private void PauseVideo()
    {
        _videoPlayer.Stop();
        _isVideoPlaying = false;
    }

    private void SetVideoTime(double time = 0)
    {
        _videoPlayer.time = time;
    }

    public void SetRuleText(string text)
    {
        _ruleText.text = text;
    }

    private void FinishPlayingVideo(VideoPlayer vp)
    {
        if(_isVideoPlaying == false) return;
        _onVideoEnd?.Invoke();
    }
}
