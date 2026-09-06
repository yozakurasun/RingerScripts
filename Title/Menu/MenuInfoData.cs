using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;
using ZLinq;

[CreateAssetMenu(fileName = "MenuInfoData", menuName = "ScriptableObjects/MenuInfoData")]
public class MenuInfoData : ScriptableObject
{
    public List<MenuData> MenuDataList = new List<MenuData>();

    public MenuInfo GetMenuInfo(MenuType type, int index)
    {
        MenuData data = MenuDataList.AsValueEnumerable().FirstOrDefault(x => x.MenuType == type);
        if (data == null)
        {
            Debug.Log($"指定TypeのMenuDataは設定されていません => {type}");
            return null;
        }
        return data.MenuInfos[index];
    }
}

[Serializable]
public class MenuData
{
    public MenuType MenuType;
    public List<MenuInfo> MenuInfos;
}

[Serializable]
public class MenuInfo
{
    public VideoClip VideoClip;
    public Sprite Sprite;
    [TextArea(3, 10)]
    public string InfoText;
}


