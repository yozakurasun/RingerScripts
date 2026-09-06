using System;
using System.Collections.Generic;
using UnityEngine;
using Assets.MAIN.Common.Scripts.Domain;
using System.Linq;

[CreateAssetMenu(fileName = "BGMClips", menuName = "ScriptableObjects/BGMClips")]
public class BGMClips : ScriptableObject
{
    public List<BGMClip> BGMClipList = new List<BGMClip>();

    public BGMClip GetBGMClip(BGMType type)
    {
        BGMClip clip = BGMClipList.FirstOrDefault(x => x.BGMType == type);
        if(clip == null)
        {
            Debug.LogWarning($"指定TypeのBGMClipが設定されていません => {type}");
        }
        return clip;
    }
}

[Serializable]
public class BGMClip
{
    public BGMType BGMType;
    public AudioClip Clip;
}