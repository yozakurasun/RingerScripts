using CharacterTypeEnums;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "ResultSpriteInfo", menuName = "ScriptableObjects/ResultSpriteInfo")]
public class ResultSpriteInfo : ScriptableObject
{
    [SerializeField] public List<TeamSpriteInfo> TeamSpriteInfos = new List<TeamSpriteInfo>();

    public SpriteInfo GetSpriteInfo(TeamType teamType)
    {
        var info = TeamSpriteInfos.FirstOrDefault(x => x.TeamType == teamType);
        return info.SpriteInfo;
    }
}

[Serializable]
public class TeamSpriteInfo
{
    public TeamType TeamType;
    public SpriteInfo SpriteInfo;
}

[Serializable]
public class SpriteInfo
{
    public Sprite BG;
    public Sprite WinTextSprite;
    public Sprite WinPlayerSprite;
}
