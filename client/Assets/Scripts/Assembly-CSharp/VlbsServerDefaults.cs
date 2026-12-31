using System;
using System.Collections.Generic;

public static class VlbsServerDefaults
{
    private static readonly string[] RpcNames =
    {
        "AutoGoal", "Chat", "CheckPlayers", "DeactiveBlock", "DeactiveBlocks", "DestroyRpc",
        "EventPickupBox", "GoalPlayer", "InstantiateRpc", "MasterPickupBox", "OnAwakeRPC",
        "OnCreatePlayer", "OnFinishRound", "OnKilledPlayer", "OnLoadNextMap", "OnSendKillerInfo",
        "OnWinPlayer", "PhotonActivePlayer", "PhotonAddDamage", "PhotonConnected", "PhotonDamage",
        "PhotonDeactivePlayer", "PhotonFireWeapon", "PhotonForce", "PhotonHideBlock", "PhotonHideBoxes",
        "PhotonNextLevel", "PhotonOnScore", "PhotonReloadWeapon", "PhotonSendTime", "PhotonSetPosition",
        "PhotonSetRotation", "PhotonSetTeam", "PhotonSetWeapon", "PhotonSpawnPlayer", "PhotonStartRound",
        "PhotonUpdateFireStatValue", "PickupItemInit", "PunPickup", "PunPickupSimple", "PunRespawn",
        "RequestForPickupItems", "RequestForPickupTimes", "SetNextJuggernaut", "StartTimer", "UpdateTimer",
        "PhotonFire", "PhotonDead", "AnotherRPCMethod", "MyRPCMethod", "EventPickupWeapon",
        "MasterPickupWeapon", "PhotonCreateWeapon", "UpdateRoundInfo", "HitPlayer", "PhotonCreateZombie",
        "SetRoles", "SetTime", "PhotonSetHealth", "PhotonSetTopList", "PhotonSetDataTopList",
        "DeactiveButton", "DeactiveButtons", "OnTest", "PhotonAddFriend", "PhotonCheckTime",
        "PhotonDeactiveBomb", "PhotonDeactiveBombExit", "PhotonDeactiveBoom", "PhotonGetSelectPlayerInfo",
        "PhotonKickPlayer", "PhotonLoadNextLevel", "PhotonMasterPickupBomb", "PhotonMasterPickupPistol",
        "PhotonMasterPickupWeapon", "PhotonNewLine", "PhotonOnPhotonPlayerConnected",
        "PhotonPickupBomb", "PhotonPickupPistol", "PhotonPickupWeapon", "PhotonSetBomb",
        "PhotonSetSelectPlayerInfo", "PhotonShow", "PhotonUpdateScore", "SetStartRoundBomb",
        "PhotonChatNewLine", "PhotonStatusNewLine", "PhotonClickButton", "PhotonAddClan", "PhotonStart"
    };

    public static ServerSettings CreateSettings()
    {
        ServerSettings settings = UnityEngine.ScriptableObject.CreateInstance<ServerSettings>();
        settings.AppID = string.Empty;
        settings.VoiceAppID = string.Empty;
        settings.ChatAppID = string.Empty;
        settings.HostType = ServerSettings.Enum108.BestRegion;
        settings.PreferredRegion = CloudRegionCode.none;
        settings.EnabledRegions = (CloudRegionFlag)(-169);
        settings.Protocol = VlbsConnectionProtocol.Udp;
        settings.ServerAddress = string.Empty;
        settings.ServerPort = 5055;
        settings.VoiceServerPort = 5055;
        settings.JoinLobby = true;
        settings.EnableLobbyStatistics = false;
        settings.PunLogging = PhotonLogLevel.ErrorsOnly;
        settings.NetworkLogging = VlbsDebugLevel.ERROR;
        settings.RunInBackground = true;
        settings.DisableAutoOpenWizard = true;
        settings.RpcList = new List<string>(RpcNames);
        return settings;
    }
}
