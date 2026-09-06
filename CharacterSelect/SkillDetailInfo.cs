using CharacterTypeEnums;
using UnityEngine;
using UnityEngine.Video;
using System.Collections.Generic;
using System.Linq;

[CreateAssetMenu(fileName = "SkillDetailInfo", menuName = "ScriptableObjects/SkillDetailInfo", order = 1)]
public class SkillDetailInfo : ScriptableObject
{
    [SerializeField] public List<SkillDetail> SkillDetails = new List<SkillDetail>();

    public SkillDetail GetSkillDetail(SkillType skillType)
    {
        var data = SkillDetails.FirstOrDefault(x => x.SkillType == skillType);
        if (data == null)
        {
            Debug.LogWarning($"SkillTypeに対応したデータがありません => {skillType}");
            return null;
        }
        return data;
    }
}

[System.Serializable]
public class SkillDetail
{
    public SkillType SkillType;
    public VideoClip Clip;
    public string SkillName;
    [TextArea(3,10)]
    public string SkillDescription;
}
