using System;
using System.Collections.Generic;
using UnityEngine;
using Assets.MAIN.Common.Scripts.Domain;
using System.Linq;

[CreateAssetMenu(fileName = "SEClips", menuName = "ScriptableObjects/SEClips")]
public class SEClips : ScriptableObject 
{
    public List<SEClip> SEClipList = new List<SEClip>();

    public SEClip GetSEClip(SEType type)
    {
        SEClip clip = SEClipList.FirstOrDefault(x => x.SEType == type);
        if (clip == null)
        {
            Debug.LogWarning($"指定TypeのSEClipが設定されていません => {type}");
        }
        return clip;
    }
}

[Serializable]
public class SEClip
{
    public SEType SEType;
    public AudioClip Clip;
}
