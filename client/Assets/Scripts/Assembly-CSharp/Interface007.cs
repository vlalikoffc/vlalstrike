using System.Collections.Generic;
using ExitGames.Client.Photon;

public interface Interface007
{
	void OnConnectedToPhoton();

	void OnLeftRoom();

	void OnMasterClientSwitched(Class012 class012_80);

	void OnPhotonCreateRoomFailed(object[] arrayOfObject30);

	void OnPhotonJoinRoomFailed(object[] arrayOfObject31);

	void OnCreatedRoom();

	void OnJoinedLobby();

	void OnLeftLobby();

	void OnFailedToConnectToPhoton(DisconnectCause disconnectCause6);

	void OnConnectionFail(DisconnectCause disconnectCause7);

	void OnDisconnectedFromPhoton();

	void OnPhotonInstantiate(Struct018 struct018_5);

	void OnReceivedRoomListUpdate();

	void OnJoinedRoom();

	void OnPhotonPlayerConnected(Class012 class012_81);

	void OnPhotonPlayerDisconnected(Class012 class012_82);

	void OnPhotonRandomJoinFailed(object[] arrayOfObject32);

	void OnConnectedToMaster();

	void OnPhotonMaxCccuReached();

	void OnPhotonCustomRoomPropertiesChanged(VlbsProps hashtable22);

	void OnPhotonPlayerPropertiesChanged(object[] arrayOfObject33);

	void OnUpdatedFriendList();

	void OnCustomAuthenticationFailed(string text781);

	void OnCustomAuthenticationResponse(Dictionary<string, object> dictionary140);

	void OnWebRpcResponse(OperationResponse operationResponse2);

	void OnOwnershipRequest(object[] arrayOfObject34);

	void OnLobbyStatisticsUpdate();

	void Method01387(Class012 class012_83);

	void Method01391(object[] arrayOfObject35);
}
