using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using CharacterTypeEnums;
using System.Linq;

[Serializable]
public class PlayerDeviceInfo
{
    public int PlayerIndex;
    public InputDevice Device;    

    public PlayerSelectData PlayerData;
}

[Serializable]
public class PlayerSelectData
{
    public TeamType TeamType;
    public CharacterType CharacterType;
    public SkillType SkillType;
}

[CreateAssetMenu(fileName = "PlayerDeviceInfoData", menuName = "ScriptableObjects/PlayerDeviceInfoData", order = 0)]
public class PlayerDeviceInfoData : ScriptableObject
{
    public const int MAX_PLAYER_COUNT = 4;
    [SerializeField] public List<PlayerDeviceInfo> DeviceInfos = new List<PlayerDeviceInfo>();

    private void OnEnable() => DeviceInfos.Clear();
    public bool IsMaxPlayers() => DeviceInfos.Count(x => x.Device != null) >= MAX_PLAYER_COUNT;

    public bool IsSameController(InputDevice inputDevice) => DeviceInfos.FirstOrDefault(x => x.Device == inputDevice) != null;

    public bool IsPlayerJoined(int playerIndex) => playerIndex < DeviceInfos.Count && DeviceInfos[playerIndex] != null;

    public InputDevice GetPlayerDevice(int playerIndex) => DeviceInfos[playerIndex].Device;

    public int SetPlayerDevice(InputDevice inputDevice)
    {
        for (int i = 0; i < DeviceInfos.Count; i++)
        {
            if (DeviceInfos[i].Device == null)
            {
                DeviceInfos[i].Device = inputDevice;
                return i;
            }
        }
        DeviceInfos.Add(new PlayerDeviceInfo { PlayerIndex = DeviceInfos.Count, Device = inputDevice });
        return DeviceInfos.Count - 1;
    }

    public PlayerSelectData GetPlayerData(int playerIndex) => DeviceInfos[playerIndex].PlayerData;

    public void SetPlayerData(int playerIndex, PlayerSelectData playerData)
    {
        if (playerIndex >= DeviceInfos.Count) return;
        DeviceInfos[playerIndex].PlayerData = playerData;
    }

    public void ResetDeviceInfos() => DeviceInfos.Clear();
}


