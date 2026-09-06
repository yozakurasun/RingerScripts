using Assets.MAIN.Common.Scripts.Domain;
using LitMotion;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;

public class SoundView : MonoBehaviour
{
    [SerializeField] private CanvasGroup _soundCanvasGroup;

    [Serializable]
    public class VolumeView
    {
        public AudioType AudioType;
        public Slider Slider;
    }
    [SerializeField] private List<VolumeView> _volumeSliderGroups = new List<VolumeView>();
    [SerializeField] private Image _selectBGImage;
    private Vector2 _selectBGDefaultPos;
    [SerializeField] private float _volumeSliderSpace;
    private Color _selectBGDefaultColor;
    [SerializeField] private Color _selectBGEndColor;
    [SerializeField] private float _selectAnimDuration;
    [SerializeField] private float _volumeSliderMoveSpeed;
    private bool _isVolumeAnim = false;
    public bool IsVolumeAnim => _isVolumeAnim;

    private CancellationTokenSource _cts = new();

    public void Initialize()
    {
        _selectBGDefaultColor = _selectBGImage.color;
        _selectBGDefaultPos = _selectBGImage.rectTransform.localPosition;
        for (int i = 0; i < _volumeSliderGroups.Count; i++)
        {
            _volumeSliderGroups[i].Slider.value = SoundService.Instance.GetVolume(_volumeSliderGroups[i].AudioType);
        }
    }

    public void DisplaySound(bool isDisplay)
    {
        if (isDisplay)
        {

        }
        _soundCanvasGroup.alpha = isDisplay ? 1 : 0;
    }

    public void SetVolumeAnim(bool isAnim)
    {
        _isVolumeAnim = isAnim;

        if (isAnim == true)
        {
            SoundService.Instance.PlaySE(SEType.Decision);
            SelectBGAnim();
        }
        else
        {
            SoundService.Instance.PlaySE(SEType.Back);
            _cts?.Cancel();
        }
    }

    public void ChangeCurrentVolumeType(AudioType audioType)
    {
        SoundService.Instance.PlaySE(SEType.Select);
        foreach (var item in _volumeSliderGroups)
        {
            if (item.AudioType == audioType)
            {
                _selectBGImage.rectTransform.localPosition = new Vector2(_selectBGDefaultPos.x, _selectBGDefaultPos.y - ((int)audioType - 1) * _volumeSliderSpace);
            }
        }
    }

    public void MoveVolumeSlider(Vector2 input, AudioType audioType)
    {
        if (_isVolumeAnim == false) return;
        if (audioType == AudioType.None) return;
        Slider slider = _volumeSliderGroups[(int)audioType - 1].Slider;
        if (slider == null) return;

        SetSliderValue(slider, input, audioType);
    }

    private void SetSliderValue(Slider slider, Vector2 input, AudioType audioType)
    {
        float value = Mathf.Clamp(slider.value + input.x * _volumeSliderMoveSpeed * Time.deltaTime, slider.minValue, slider.maxValue);
        slider.value = value;
        SoundService.Instance.SetVolume(audioType, value);
    }

    private async void SelectBGAnim()
    {
        _cts = new CancellationTokenSource();

        try
        {
            await LMotion.Create(_selectBGDefaultColor, _selectBGEndColor, _selectAnimDuration)
            .WithEase(Ease.Linear)
            .WithLoops(-1, LoopType.Yoyo)
            .Bind(color =>
            {
                _selectBGImage.color = color;
            }).ToUniTask(_cts.Token);
        }
        catch
        {
            _selectBGImage.color = _selectBGDefaultColor;
        }
    }
}
