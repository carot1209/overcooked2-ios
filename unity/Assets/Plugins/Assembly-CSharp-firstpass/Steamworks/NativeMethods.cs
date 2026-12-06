using System;
using System.Runtime.InteropServices;
using System.Security;

namespace Steamworks
{
	[SuppressUnmanagedCodeSecurity]
	internal static class NativeMethods
	{
		internal const string NativeLibraryName = "CSteamworks";

		internal const string NativeLibrary_SDKEncryptedAppTicket = "sdkencryptedappticket";

		public static bool SteamAPI_Init() { return default(bool); }

		public static void SteamAPI_Shutdown() {}

		public static bool SteamAPI_RestartAppIfNecessary(AppId_t unOwnAppID) { return default(bool); }

		public static void SteamAPI_ReleaseCurrentThreadMemory() {}

		public static void SteamAPI_WriteMiniDump(uint uStructuredExceptionCode, IntPtr pvExceptionInfo, uint uBuildID) {}

		public static void SteamAPI_SetMiniDumpComment(InteropHelp.UTF8StringHandle pchMsg) {}

		public static void SteamAPI_RunCallbacks() {}

		public static void SteamAPI_RegisterCallback(IntPtr pCallback, int iCallback) {}

		public static void SteamAPI_UnregisterCallback(IntPtr pCallback) {}

		public static void SteamAPI_RegisterCallResult(IntPtr pCallback, ulong hAPICall) {}

		public static void SteamAPI_UnregisterCallResult(IntPtr pCallback, ulong hAPICall) {}

		public static bool SteamAPI_IsSteamRunning() { return default(bool); }

		public static void Steam_RunCallbacks(HSteamPipe hSteamPipe, bool bGameServerCallbacks) {}

		public static void Steam_RegisterInterfaceFuncs(IntPtr hModule) {}

		public static int Steam_GetHSteamUserCurrent() { return default(int); }

		public static int SteamAPI_GetSteamInstallPath() { return default(int); }

		public static int SteamAPI_GetHSteamPipe() { return default(int); }

		public static void SteamAPI_SetTryCatchCallbacks(bool bTryCatchCallbacks) {}

		public static int SteamAPI_GetHSteamUser() { return default(int); }

		public static void SteamInternal_CreateInterface(IntPtr ver) {}

		public static void SteamAPI_UseBreakpadCrashHandler(InteropHelp.UTF8StringHandle pchVersion, InteropHelp.UTF8StringHandle pchDate, InteropHelp.UTF8StringHandle pchTime, bool bFullMemoryDumps, IntPtr pvContext, IntPtr m_pfnPreMinidumpCallback) {}

		public static void SteamAPI_SetBreakpadAppID(uint unAppID) {}

		public static bool SteamGameServer_Init(uint unIP, ushort usSteamPort, ushort usGamePort, ushort usQueryPort, EServerMode eServerMode, InteropHelp.UTF8StringHandle pchVersionString) { return default(bool); }

		public static void SteamGameServer_Shutdown() {}

		public static void SteamGameServer_RunCallbacks() {}

		public static void SteamGameServer_ReleaseCurrentThreadMemory() {}

		public static bool SteamGameServer_BSecure() { return default(bool); }

		public static ulong SteamGameServer_GetSteamID() { return default(ulong); }

		public static int SteamGameServer_GetHSteamPipe() { return default(int); }

		public static int SteamGameServer_GetHSteamUser() { return default(int); }

		public static bool SteamInternal_GameServer_Init(uint unIP, ushort usPort, ushort usGamePort, ushort usQueryPort, EServerMode eServerMode, InteropHelp.UTF8StringHandle pchVersionString) { return default(bool); }

		public static IntPtr SteamClient() { return default(IntPtr); }

		public static IntPtr SteamGameServerClient() { return default(IntPtr); }

		public static bool SteamEncryptedAppTicket_BDecryptTicket(byte[] rgubTicketEncrypted, uint cubTicketEncrypted, byte[] rgubTicketDecrypted, ref uint pcubTicketDecrypted, byte[] rgubKey, int cubKey) { return default(bool); }

		public static bool SteamEncryptedAppTicket_BIsTicketForApp(byte[] rgubTicketDecrypted, uint cubTicketDecrypted, AppId_t nAppID) { return default(bool); }

		public static uint SteamEncryptedAppTicket_GetTicketIssueTime(byte[] rgubTicketDecrypted, uint cubTicketDecrypted) { return default(uint); }

		public static void SteamEncryptedAppTicket_GetTicketSteamID(byte[] rgubTicketDecrypted, uint cubTicketDecrypted, out CSteamID psteamID) { psteamID = default(CSteamID); }

		public static uint SteamEncryptedAppTicket_GetTicketAppID(byte[] rgubTicketDecrypted, uint cubTicketDecrypted) { return default(uint); }

		public static bool SteamEncryptedAppTicket_BUserOwnsAppInTicket(byte[] rgubTicketDecrypted, uint cubTicketDecrypted, AppId_t nAppID) { return default(bool); }

		public static bool SteamEncryptedAppTicket_BUserIsVacBanned(byte[] rgubTicketDecrypted, uint cubTicketDecrypted) { return default(bool); }

		public static IntPtr SteamEncryptedAppTicket_GetUserVariableData(byte[] rgubTicketDecrypted, uint cubTicketDecrypted, out uint pcubUserData) { pcubUserData = default(uint); return default(IntPtr); }

		public static uint ISteamAppList_GetNumInstalledApps() { return default(uint); }

		public static uint ISteamAppList_GetInstalledApps(AppId_t[] pvecAppID, uint unMaxAppIDs) { return default(uint); }

		public static int ISteamAppList_GetAppName(AppId_t nAppID, IntPtr pchName, int cchNameMax) { return default(int); }

		public static int ISteamAppList_GetAppInstallDir(AppId_t nAppID, IntPtr pchDirectory, int cchNameMax) { return default(int); }

		public static int ISteamAppList_GetAppBuildId(AppId_t nAppID) { return default(int); }

		public static bool ISteamApps_BIsSubscribed() { return default(bool); }

		public static bool ISteamApps_BIsLowViolence() { return default(bool); }

		public static bool ISteamApps_BIsCybercafe() { return default(bool); }

		public static bool ISteamApps_BIsVACBanned() { return default(bool); }

		public static IntPtr ISteamApps_GetCurrentGameLanguage() { return default(IntPtr); }

		public static IntPtr ISteamApps_GetAvailableGameLanguages() { return default(IntPtr); }

		public static bool ISteamApps_BIsSubscribedApp(AppId_t appID) { return default(bool); }

		public static bool ISteamApps_BIsDlcInstalled(AppId_t appID) { return default(bool); }

		public static uint ISteamApps_GetEarliestPurchaseUnixTime(AppId_t nAppID) { return default(uint); }

		public static bool ISteamApps_BIsSubscribedFromFreeWeekend() { return default(bool); }

		public static int ISteamApps_GetDLCCount() { return default(int); }

		public static bool ISteamApps_BGetDLCDataByIndex(int iDLC, out AppId_t pAppID, out bool pbAvailable, IntPtr pchName, int cchNameBufferSize) { pAppID = default(AppId_t); pbAvailable = default(bool); return default(bool); }

		public static void ISteamApps_InstallDLC(AppId_t nAppID) {}

		public static void ISteamApps_UninstallDLC(AppId_t nAppID) {}

		public static void ISteamApps_RequestAppProofOfPurchaseKey(AppId_t nAppID) {}

		public static bool ISteamApps_GetCurrentBetaName(IntPtr pchName, int cchNameBufferSize) { return default(bool); }

		public static bool ISteamApps_MarkContentCorrupt(bool bMissingFilesOnly) { return default(bool); }

		public static uint ISteamApps_GetInstalledDepots(AppId_t appID, DepotId_t[] pvecDepots, uint cMaxDepots) { return default(uint); }

		public static uint ISteamApps_GetAppInstallDir(AppId_t appID, IntPtr pchFolder, uint cchFolderBufferSize) { return default(uint); }

		public static bool ISteamApps_BIsAppInstalled(AppId_t appID) { return default(bool); }

		public static ulong ISteamApps_GetAppOwner() { return default(ulong); }

		public static IntPtr ISteamApps_GetLaunchQueryParam(InteropHelp.UTF8StringHandle pchKey) { return default(IntPtr); }

		public static bool ISteamApps_GetDlcDownloadProgress(AppId_t nAppID, out ulong punBytesDownloaded, out ulong punBytesTotal) { punBytesDownloaded = default(ulong); punBytesTotal = default(ulong); return default(bool); }

		public static int ISteamApps_GetAppBuildId() { return default(int); }

		public static void ISteamApps_RequestAllProofOfPurchaseKeys() {}

		public static ulong ISteamApps_GetFileDetails(InteropHelp.UTF8StringHandle pszFileName) { return default(ulong); }

		public static int ISteamClient_CreateSteamPipe() { return default(int); }

		public static bool ISteamClient_BReleaseSteamPipe(HSteamPipe hSteamPipe) { return default(bool); }

		public static int ISteamClient_ConnectToGlobalUser(HSteamPipe hSteamPipe) { return default(int); }

		public static int ISteamClient_CreateLocalUser(out HSteamPipe phSteamPipe, EAccountType eAccountType) { phSteamPipe = default(HSteamPipe); return default(int); }

		public static void ISteamClient_ReleaseUser(HSteamPipe hSteamPipe, HSteamUser hUser) {}

		public static IntPtr ISteamClient_GetISteamUser(HSteamUser hSteamUser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamGameServer(HSteamUser hSteamUser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static void ISteamClient_SetLocalIPBinding(uint unIP, ushort usPort) {}

		public static IntPtr ISteamClient_GetISteamFriends(HSteamUser hSteamUser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamUtils(HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamMatchmaking(HSteamUser hSteamUser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamMatchmakingServers(HSteamUser hSteamUser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamGenericInterface(HSteamUser hSteamUser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamUserStats(HSteamUser hSteamUser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamGameServerStats(HSteamUser hSteamuser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamApps(HSteamUser hSteamUser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamNetworking(HSteamUser hSteamUser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamRemoteStorage(HSteamUser hSteamuser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamScreenshots(HSteamUser hSteamuser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static uint ISteamClient_GetIPCCallCount() { return default(uint); }

		public static void ISteamClient_SetWarningMessageHook(SteamAPIWarningMessageHook_t pFunction) {}

		public static bool ISteamClient_BShutdownIfAllPipesClosed() { return default(bool); }

		public static IntPtr ISteamClient_GetISteamHTTP(HSteamUser hSteamuser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamUnifiedMessages(HSteamUser hSteamuser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamController(HSteamUser hSteamUser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamUGC(HSteamUser hSteamUser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamAppList(HSteamUser hSteamUser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamMusic(HSteamUser hSteamuser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamMusicRemote(HSteamUser hSteamuser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamHTMLSurface(HSteamUser hSteamuser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamInventory(HSteamUser hSteamuser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static IntPtr ISteamClient_GetISteamVideo(HSteamUser hSteamuser, HSteamPipe hSteamPipe, InteropHelp.UTF8StringHandle pchVersion) { return default(IntPtr); }

		public static bool ISteamController_Init() { return default(bool); }

		public static bool ISteamController_Shutdown() { return default(bool); }

		public static void ISteamController_RunFrame() {}

		public static int ISteamController_GetConnectedControllers(ControllerHandle_t[] handlesOut) { return default(int); }

		public static bool ISteamController_ShowBindingPanel(ControllerHandle_t controllerHandle) { return default(bool); }

		public static ulong ISteamController_GetActionSetHandle(InteropHelp.UTF8StringHandle pszActionSetName) { return default(ulong); }

		public static void ISteamController_ActivateActionSet(ControllerHandle_t controllerHandle, ControllerActionSetHandle_t actionSetHandle) {}

		public static ulong ISteamController_GetCurrentActionSet(ControllerHandle_t controllerHandle) { return default(ulong); }

		public static ulong ISteamController_GetDigitalActionHandle(InteropHelp.UTF8StringHandle pszActionName) { return default(ulong); }

		public static ControllerDigitalActionData_t ISteamController_GetDigitalActionData(ControllerHandle_t controllerHandle, ControllerDigitalActionHandle_t digitalActionHandle) { return default(ControllerDigitalActionData_t); }

		public static int ISteamController_GetDigitalActionOrigins(ControllerHandle_t controllerHandle, ControllerActionSetHandle_t actionSetHandle, ControllerDigitalActionHandle_t digitalActionHandle, EControllerActionOrigin[] originsOut) { return default(int); }

		public static ulong ISteamController_GetAnalogActionHandle(InteropHelp.UTF8StringHandle pszActionName) { return default(ulong); }

		public static ControllerAnalogActionData_t ISteamController_GetAnalogActionData(ControllerHandle_t controllerHandle, ControllerAnalogActionHandle_t analogActionHandle) { return default(ControllerAnalogActionData_t); }

		public static int ISteamController_GetAnalogActionOrigins(ControllerHandle_t controllerHandle, ControllerActionSetHandle_t actionSetHandle, ControllerAnalogActionHandle_t analogActionHandle, EControllerActionOrigin[] originsOut) { return default(int); }

		public static void ISteamController_StopAnalogActionMomentum(ControllerHandle_t controllerHandle, ControllerAnalogActionHandle_t eAction) {}

		public static void ISteamController_TriggerHapticPulse(ControllerHandle_t controllerHandle, ESteamControllerPad eTargetPad, ushort usDurationMicroSec) {}

		public static void ISteamController_TriggerRepeatedHapticPulse(ControllerHandle_t controllerHandle, ESteamControllerPad eTargetPad, ushort usDurationMicroSec, ushort usOffMicroSec, ushort unRepeat, uint nFlags) {}

		public static void ISteamController_TriggerVibration(ControllerHandle_t controllerHandle, ushort usLeftSpeed, ushort usRightSpeed) {}

		public static void ISteamController_SetLEDColor(ControllerHandle_t controllerHandle, byte nColorR, byte nColorG, byte nColorB, uint nFlags) {}

		public static int ISteamController_GetGamepadIndexForController(ControllerHandle_t ulControllerHandle) { return default(int); }

		public static ulong ISteamController_GetControllerForGamepadIndex(int nIndex) { return default(ulong); }

		public static ControllerMotionData_t ISteamController_GetMotionData(ControllerHandle_t controllerHandle) { return default(ControllerMotionData_t); }

		public static bool ISteamController_ShowDigitalActionOrigins(ControllerHandle_t controllerHandle, ControllerDigitalActionHandle_t digitalActionHandle, float flScale, float flXPosition, float flYPosition) { return default(bool); }

		public static bool ISteamController_ShowAnalogActionOrigins(ControllerHandle_t controllerHandle, ControllerAnalogActionHandle_t analogActionHandle, float flScale, float flXPosition, float flYPosition) { return default(bool); }

		public static IntPtr ISteamController_GetStringForActionOrigin(EControllerActionOrigin eOrigin) { return default(IntPtr); }

		public static IntPtr ISteamController_GetGlyphForActionOrigin(EControllerActionOrigin eOrigin) { return default(IntPtr); }

		public static IntPtr ISteamFriends_GetPersonaName() { return default(IntPtr); }

		public static ulong ISteamFriends_SetPersonaName(InteropHelp.UTF8StringHandle pchPersonaName) { return default(ulong); }

		public static EPersonaState ISteamFriends_GetPersonaState() { return default(EPersonaState); }

		public static int ISteamFriends_GetFriendCount(EFriendFlags iFriendFlags) { return default(int); }

		public static ulong ISteamFriends_GetFriendByIndex(int iFriend, EFriendFlags iFriendFlags) { return default(ulong); }

		public static EFriendRelationship ISteamFriends_GetFriendRelationship(CSteamID steamIDFriend) { return default(EFriendRelationship); }

		public static EPersonaState ISteamFriends_GetFriendPersonaState(CSteamID steamIDFriend) { return default(EPersonaState); }

		public static IntPtr ISteamFriends_GetFriendPersonaName(CSteamID steamIDFriend) { return default(IntPtr); }

		public static bool ISteamFriends_GetFriendGamePlayed(CSteamID steamIDFriend, out FriendGameInfo_t pFriendGameInfo) { pFriendGameInfo = default(FriendGameInfo_t); return default(bool); }

		public static IntPtr ISteamFriends_GetFriendPersonaNameHistory(CSteamID steamIDFriend, int iPersonaName) { return default(IntPtr); }

		public static int ISteamFriends_GetFriendSteamLevel(CSteamID steamIDFriend) { return default(int); }

		public static IntPtr ISteamFriends_GetPlayerNickname(CSteamID steamIDPlayer) { return default(IntPtr); }

		public static int ISteamFriends_GetFriendsGroupCount() { return default(int); }

		public static short ISteamFriends_GetFriendsGroupIDByIndex(int iFG) { return default(short); }

		public static IntPtr ISteamFriends_GetFriendsGroupName(FriendsGroupID_t friendsGroupID) { return default(IntPtr); }

		public static int ISteamFriends_GetFriendsGroupMembersCount(FriendsGroupID_t friendsGroupID) { return default(int); }

		public static void ISteamFriends_GetFriendsGroupMembersList(FriendsGroupID_t friendsGroupID, CSteamID[] pOutSteamIDMembers, int nMembersCount) {}

		public static bool ISteamFriends_HasFriend(CSteamID steamIDFriend, EFriendFlags iFriendFlags) { return default(bool); }

		public static int ISteamFriends_GetClanCount() { return default(int); }

		public static ulong ISteamFriends_GetClanByIndex(int iClan) { return default(ulong); }

		public static IntPtr ISteamFriends_GetClanName(CSteamID steamIDClan) { return default(IntPtr); }

		public static IntPtr ISteamFriends_GetClanTag(CSteamID steamIDClan) { return default(IntPtr); }

		public static bool ISteamFriends_GetClanActivityCounts(CSteamID steamIDClan, out int pnOnline, out int pnInGame, out int pnChatting) { pnOnline = default(int); pnInGame = default(int); pnChatting = default(int); return default(bool); }

		public static ulong ISteamFriends_DownloadClanActivityCounts(CSteamID[] psteamIDClans, int cClansToRequest) { return default(ulong); }

		public static int ISteamFriends_GetFriendCountFromSource(CSteamID steamIDSource) { return default(int); }

		public static ulong ISteamFriends_GetFriendFromSourceByIndex(CSteamID steamIDSource, int iFriend) { return default(ulong); }

		public static bool ISteamFriends_IsUserInSource(CSteamID steamIDUser, CSteamID steamIDSource) { return default(bool); }

		public static void ISteamFriends_SetInGameVoiceSpeaking(CSteamID steamIDUser, bool bSpeaking) {}

		public static void ISteamFriends_ActivateGameOverlay(InteropHelp.UTF8StringHandle pchDialog) {}

		public static void ISteamFriends_ActivateGameOverlayToUser(InteropHelp.UTF8StringHandle pchDialog, CSteamID steamID) {}

		public static void ISteamFriends_ActivateGameOverlayToWebPage(InteropHelp.UTF8StringHandle pchURL) {}

		public static void ISteamFriends_ActivateGameOverlayToStore(AppId_t nAppID, EOverlayToStoreFlag eFlag) {}

		public static void ISteamFriends_SetPlayedWith(CSteamID steamIDUserPlayedWith) {}

		public static void ISteamFriends_ActivateGameOverlayInviteDialog(CSteamID steamIDLobby) {}

		public static int ISteamFriends_GetSmallFriendAvatar(CSteamID steamIDFriend) { return default(int); }

		public static int ISteamFriends_GetMediumFriendAvatar(CSteamID steamIDFriend) { return default(int); }

		public static int ISteamFriends_GetLargeFriendAvatar(CSteamID steamIDFriend) { return default(int); }

		public static bool ISteamFriends_RequestUserInformation(CSteamID steamIDUser, bool bRequireNameOnly) { return default(bool); }

		public static ulong ISteamFriends_RequestClanOfficerList(CSteamID steamIDClan) { return default(ulong); }

		public static ulong ISteamFriends_GetClanOwner(CSteamID steamIDClan) { return default(ulong); }

		public static int ISteamFriends_GetClanOfficerCount(CSteamID steamIDClan) { return default(int); }

		public static ulong ISteamFriends_GetClanOfficerByIndex(CSteamID steamIDClan, int iOfficer) { return default(ulong); }

		public static uint ISteamFriends_GetUserRestrictions() { return default(uint); }

		public static bool ISteamFriends_SetRichPresence(InteropHelp.UTF8StringHandle pchKey, InteropHelp.UTF8StringHandle pchValue) { return default(bool); }

		public static void ISteamFriends_ClearRichPresence() {}

		public static IntPtr ISteamFriends_GetFriendRichPresence(CSteamID steamIDFriend, InteropHelp.UTF8StringHandle pchKey) { return default(IntPtr); }

		public static int ISteamFriends_GetFriendRichPresenceKeyCount(CSteamID steamIDFriend) { return default(int); }

		public static IntPtr ISteamFriends_GetFriendRichPresenceKeyByIndex(CSteamID steamIDFriend, int iKey) { return default(IntPtr); }

		public static void ISteamFriends_RequestFriendRichPresence(CSteamID steamIDFriend) {}

		public static bool ISteamFriends_InviteUserToGame(CSteamID steamIDFriend, InteropHelp.UTF8StringHandle pchConnectString) { return default(bool); }

		public static int ISteamFriends_GetCoplayFriendCount() { return default(int); }

		public static ulong ISteamFriends_GetCoplayFriend(int iCoplayFriend) { return default(ulong); }

		public static int ISteamFriends_GetFriendCoplayTime(CSteamID steamIDFriend) { return default(int); }

		public static uint ISteamFriends_GetFriendCoplayGame(CSteamID steamIDFriend) { return default(uint); }

		public static ulong ISteamFriends_JoinClanChatRoom(CSteamID steamIDClan) { return default(ulong); }

		public static bool ISteamFriends_LeaveClanChatRoom(CSteamID steamIDClan) { return default(bool); }

		public static int ISteamFriends_GetClanChatMemberCount(CSteamID steamIDClan) { return default(int); }

		public static ulong ISteamFriends_GetChatMemberByIndex(CSteamID steamIDClan, int iUser) { return default(ulong); }

		public static bool ISteamFriends_SendClanChatMessage(CSteamID steamIDClanChat, InteropHelp.UTF8StringHandle pchText) { return default(bool); }

		public static int ISteamFriends_GetClanChatMessage(CSteamID steamIDClanChat, int iMessage, IntPtr prgchText, int cchTextMax, out EChatEntryType peChatEntryType, out CSteamID psteamidChatter) { peChatEntryType = default(EChatEntryType); psteamidChatter = default(CSteamID); return default(int); }

		public static bool ISteamFriends_IsClanChatAdmin(CSteamID steamIDClanChat, CSteamID steamIDUser) { return default(bool); }

		public static bool ISteamFriends_IsClanChatWindowOpenInSteam(CSteamID steamIDClanChat) { return default(bool); }

		public static bool ISteamFriends_OpenClanChatWindowInSteam(CSteamID steamIDClanChat) { return default(bool); }

		public static bool ISteamFriends_CloseClanChatWindowInSteam(CSteamID steamIDClanChat) { return default(bool); }

		public static bool ISteamFriends_SetListenForFriendsMessages(bool bInterceptEnabled) { return default(bool); }

		public static bool ISteamFriends_ReplyToFriendMessage(CSteamID steamIDFriend, InteropHelp.UTF8StringHandle pchMsgToSend) { return default(bool); }

		public static int ISteamFriends_GetFriendMessage(CSteamID steamIDFriend, int iMessageID, IntPtr pvData, int cubData, out EChatEntryType peChatEntryType) { peChatEntryType = default(EChatEntryType); return default(int); }

		public static ulong ISteamFriends_GetFollowerCount(CSteamID steamID) { return default(ulong); }

		public static ulong ISteamFriends_IsFollowing(CSteamID steamID) { return default(ulong); }

		public static ulong ISteamFriends_EnumerateFollowingList(uint unStartIndex) { return default(ulong); }

		public static bool ISteamGameServer_InitGameServer(uint unIP, ushort usGamePort, ushort usQueryPort, uint unFlags, AppId_t nGameAppId, InteropHelp.UTF8StringHandle pchVersionString) { return default(bool); }

		public static void ISteamGameServer_SetProduct(InteropHelp.UTF8StringHandle pszProduct) {}

		public static void ISteamGameServer_SetGameDescription(InteropHelp.UTF8StringHandle pszGameDescription) {}

		public static void ISteamGameServer_SetModDir(InteropHelp.UTF8StringHandle pszModDir) {}

		public static void ISteamGameServer_SetDedicatedServer(bool bDedicated) {}

		public static void ISteamGameServer_LogOn(InteropHelp.UTF8StringHandle pszToken) {}

		public static void ISteamGameServer_LogOnAnonymous() {}

		public static void ISteamGameServer_LogOff() {}

		public static bool ISteamGameServer_BLoggedOn() { return default(bool); }

		public static bool ISteamGameServer_BSecure() { return default(bool); }

		public static ulong ISteamGameServer_GetSteamID() { return default(ulong); }

		public static bool ISteamGameServer_WasRestartRequested() { return default(bool); }

		public static void ISteamGameServer_SetMaxPlayerCount(int cPlayersMax) {}

		public static void ISteamGameServer_SetBotPlayerCount(int cBotplayers) {}

		public static void ISteamGameServer_SetServerName(InteropHelp.UTF8StringHandle pszServerName) {}

		public static void ISteamGameServer_SetMapName(InteropHelp.UTF8StringHandle pszMapName) {}

		public static void ISteamGameServer_SetPasswordProtected(bool bPasswordProtected) {}

		public static void ISteamGameServer_SetSpectatorPort(ushort unSpectatorPort) {}

		public static void ISteamGameServer_SetSpectatorServerName(InteropHelp.UTF8StringHandle pszSpectatorServerName) {}

		public static void ISteamGameServer_ClearAllKeyValues() {}

		public static void ISteamGameServer_SetKeyValue(InteropHelp.UTF8StringHandle pKey, InteropHelp.UTF8StringHandle pValue) {}

		public static void ISteamGameServer_SetGameTags(InteropHelp.UTF8StringHandle pchGameTags) {}

		public static void ISteamGameServer_SetGameData(InteropHelp.UTF8StringHandle pchGameData) {}

		public static void ISteamGameServer_SetRegion(InteropHelp.UTF8StringHandle pszRegion) {}

		public static bool ISteamGameServer_SendUserConnectAndAuthenticate(uint unIPClient, byte[] pvAuthBlob, uint cubAuthBlobSize, out CSteamID pSteamIDUser) { pSteamIDUser = default(CSteamID); return default(bool); }

		public static ulong ISteamGameServer_CreateUnauthenticatedUserConnection() { return default(ulong); }

		public static void ISteamGameServer_SendUserDisconnect(CSteamID steamIDUser) {}

		public static bool ISteamGameServer_BUpdateUserData(CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchPlayerName, uint uScore) { return default(bool); }

		public static uint ISteamGameServer_GetAuthSessionTicket(byte[] pTicket, int cbMaxTicket, out uint pcbTicket) { pcbTicket = default(uint); return default(uint); }

		public static EBeginAuthSessionResult ISteamGameServer_BeginAuthSession(byte[] pAuthTicket, int cbAuthTicket, CSteamID steamID) { return default(EBeginAuthSessionResult); }

		public static void ISteamGameServer_EndAuthSession(CSteamID steamID) {}

		public static void ISteamGameServer_CancelAuthTicket(HAuthTicket hAuthTicket) {}

		public static EUserHasLicenseForAppResult ISteamGameServer_UserHasLicenseForApp(CSteamID steamID, AppId_t appID) { return default(EUserHasLicenseForAppResult); }

		public static bool ISteamGameServer_RequestUserGroupStatus(CSteamID steamIDUser, CSteamID steamIDGroup) { return default(bool); }

		public static void ISteamGameServer_GetGameplayStats() {}

		public static ulong ISteamGameServer_GetServerReputation() { return default(ulong); }

		public static uint ISteamGameServer_GetPublicIP() { return default(uint); }

		public static bool ISteamGameServer_HandleIncomingPacket(byte[] pData, int cbData, uint srcIP, ushort srcPort) { return default(bool); }

		public static int ISteamGameServer_GetNextOutgoingPacket(byte[] pOut, int cbMaxOut, out uint pNetAdr, out ushort pPort) { pNetAdr = default(uint); pPort = default(ushort); return default(int); }

		public static void ISteamGameServer_EnableHeartbeats(bool bActive) {}

		public static void ISteamGameServer_SetHeartbeatInterval(int iHeartbeatInterval) {}

		public static void ISteamGameServer_ForceHeartbeat() {}

		public static ulong ISteamGameServer_AssociateWithClan(CSteamID steamIDClan) { return default(ulong); }

		public static ulong ISteamGameServer_ComputeNewPlayerCompatibility(CSteamID steamIDNewPlayer) { return default(ulong); }

		public static ulong ISteamGameServerStats_RequestUserStats(CSteamID steamIDUser) { return default(ulong); }

		public static bool ISteamGameServerStats_GetUserStat(CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchName, out int pData) { pData = default(int); return default(bool); }

		public static bool ISteamGameServerStats_GetUserStat_(CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchName, out float pData) { pData = default(float); return default(bool); }

		public static bool ISteamGameServerStats_GetUserAchievement(CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchName, out bool pbAchieved) { pbAchieved = default(bool); return default(bool); }

		public static bool ISteamGameServerStats_SetUserStat(CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchName, int nData) { return default(bool); }

		public static bool ISteamGameServerStats_SetUserStat_(CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchName, float fData) { return default(bool); }

		public static bool ISteamGameServerStats_UpdateUserAvgRateStat(CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchName, float flCountThisSession, double dSessionLength) { return default(bool); }

		public static bool ISteamGameServerStats_SetUserAchievement(CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchName) { return default(bool); }

		public static bool ISteamGameServerStats_ClearUserAchievement(CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchName) { return default(bool); }

		public static ulong ISteamGameServerStats_StoreUserStats(CSteamID steamIDUser) { return default(ulong); }

		public static bool ISteamHTMLSurface_Init() { return default(bool); }

		public static bool ISteamHTMLSurface_Shutdown() { return default(bool); }

		public static ulong ISteamHTMLSurface_CreateBrowser(InteropHelp.UTF8StringHandle pchUserAgent, InteropHelp.UTF8StringHandle pchUserCSS) { return default(ulong); }

		public static void ISteamHTMLSurface_RemoveBrowser(HHTMLBrowser unBrowserHandle) {}

		public static void ISteamHTMLSurface_LoadURL(HHTMLBrowser unBrowserHandle, InteropHelp.UTF8StringHandle pchURL, InteropHelp.UTF8StringHandle pchPostData) {}

		public static void ISteamHTMLSurface_SetSize(HHTMLBrowser unBrowserHandle, uint unWidth, uint unHeight) {}

		public static void ISteamHTMLSurface_StopLoad(HHTMLBrowser unBrowserHandle) {}

		public static void ISteamHTMLSurface_Reload(HHTMLBrowser unBrowserHandle) {}

		public static void ISteamHTMLSurface_GoBack(HHTMLBrowser unBrowserHandle) {}

		public static void ISteamHTMLSurface_GoForward(HHTMLBrowser unBrowserHandle) {}

		public static void ISteamHTMLSurface_AddHeader(HHTMLBrowser unBrowserHandle, InteropHelp.UTF8StringHandle pchKey, InteropHelp.UTF8StringHandle pchValue) {}

		public static void ISteamHTMLSurface_ExecuteJavascript(HHTMLBrowser unBrowserHandle, InteropHelp.UTF8StringHandle pchScript) {}

		public static void ISteamHTMLSurface_MouseUp(HHTMLBrowser unBrowserHandle, EHTMLMouseButton eMouseButton) {}

		public static void ISteamHTMLSurface_MouseDown(HHTMLBrowser unBrowserHandle, EHTMLMouseButton eMouseButton) {}

		public static void ISteamHTMLSurface_MouseDoubleClick(HHTMLBrowser unBrowserHandle, EHTMLMouseButton eMouseButton) {}

		public static void ISteamHTMLSurface_MouseMove(HHTMLBrowser unBrowserHandle, int x, int y) {}

		public static void ISteamHTMLSurface_MouseWheel(HHTMLBrowser unBrowserHandle, int nDelta) {}

		public static void ISteamHTMLSurface_KeyDown(HHTMLBrowser unBrowserHandle, uint nNativeKeyCode, EHTMLKeyModifiers eHTMLKeyModifiers) {}

		public static void ISteamHTMLSurface_KeyUp(HHTMLBrowser unBrowserHandle, uint nNativeKeyCode, EHTMLKeyModifiers eHTMLKeyModifiers) {}

		public static void ISteamHTMLSurface_KeyChar(HHTMLBrowser unBrowserHandle, uint cUnicodeChar, EHTMLKeyModifiers eHTMLKeyModifiers) {}

		public static void ISteamHTMLSurface_SetHorizontalScroll(HHTMLBrowser unBrowserHandle, uint nAbsolutePixelScroll) {}

		public static void ISteamHTMLSurface_SetVerticalScroll(HHTMLBrowser unBrowserHandle, uint nAbsolutePixelScroll) {}

		public static void ISteamHTMLSurface_SetKeyFocus(HHTMLBrowser unBrowserHandle, bool bHasKeyFocus) {}

		public static void ISteamHTMLSurface_ViewSource(HHTMLBrowser unBrowserHandle) {}

		public static void ISteamHTMLSurface_CopyToClipboard(HHTMLBrowser unBrowserHandle) {}

		public static void ISteamHTMLSurface_PasteFromClipboard(HHTMLBrowser unBrowserHandle) {}

		public static void ISteamHTMLSurface_Find(HHTMLBrowser unBrowserHandle, InteropHelp.UTF8StringHandle pchSearchStr, bool bCurrentlyInFind, bool bReverse) {}

		public static void ISteamHTMLSurface_StopFind(HHTMLBrowser unBrowserHandle) {}

		public static void ISteamHTMLSurface_GetLinkAtPosition(HHTMLBrowser unBrowserHandle, int x, int y) {}

		public static void ISteamHTMLSurface_SetCookie(InteropHelp.UTF8StringHandle pchHostname, InteropHelp.UTF8StringHandle pchKey, InteropHelp.UTF8StringHandle pchValue, InteropHelp.UTF8StringHandle pchPath, uint nExpires, bool bSecure, bool bHTTPOnly) {}

		public static void ISteamHTMLSurface_SetPageScaleFactor(HHTMLBrowser unBrowserHandle, float flZoom, int nPointX, int nPointY) {}

		public static void ISteamHTMLSurface_SetBackgroundMode(HHTMLBrowser unBrowserHandle, bool bBackgroundMode) {}

		public static void ISteamHTMLSurface_AllowStartRequest(HHTMLBrowser unBrowserHandle, bool bAllowed) {}

		public static void ISteamHTMLSurface_JSDialogResponse(HHTMLBrowser unBrowserHandle, bool bResult) {}

		public static void ISteamHTMLSurface_FileLoadDialogResponse(HHTMLBrowser unBrowserHandle, IntPtr pchSelectedFiles) {}

		public static uint ISteamHTTP_CreateHTTPRequest(EHTTPMethod eHTTPRequestMethod, InteropHelp.UTF8StringHandle pchAbsoluteURL) { return default(uint); }

		public static bool ISteamHTTP_SetHTTPRequestContextValue(HTTPRequestHandle hRequest, ulong ulContextValue) { return default(bool); }

		public static bool ISteamHTTP_SetHTTPRequestNetworkActivityTimeout(HTTPRequestHandle hRequest, uint unTimeoutSeconds) { return default(bool); }

		public static bool ISteamHTTP_SetHTTPRequestHeaderValue(HTTPRequestHandle hRequest, InteropHelp.UTF8StringHandle pchHeaderName, InteropHelp.UTF8StringHandle pchHeaderValue) { return default(bool); }

		public static bool ISteamHTTP_SetHTTPRequestGetOrPostParameter(HTTPRequestHandle hRequest, InteropHelp.UTF8StringHandle pchParamName, InteropHelp.UTF8StringHandle pchParamValue) { return default(bool); }

		public static bool ISteamHTTP_SendHTTPRequest(HTTPRequestHandle hRequest, out SteamAPICall_t pCallHandle) { pCallHandle = default(SteamAPICall_t); return default(bool); }

		public static bool ISteamHTTP_SendHTTPRequestAndStreamResponse(HTTPRequestHandle hRequest, out SteamAPICall_t pCallHandle) { pCallHandle = default(SteamAPICall_t); return default(bool); }

		public static bool ISteamHTTP_DeferHTTPRequest(HTTPRequestHandle hRequest) { return default(bool); }

		public static bool ISteamHTTP_PrioritizeHTTPRequest(HTTPRequestHandle hRequest) { return default(bool); }

		public static bool ISteamHTTP_GetHTTPResponseHeaderSize(HTTPRequestHandle hRequest, InteropHelp.UTF8StringHandle pchHeaderName, out uint unResponseHeaderSize) { unResponseHeaderSize = default(uint); return default(bool); }

		public static bool ISteamHTTP_GetHTTPResponseHeaderValue(HTTPRequestHandle hRequest, InteropHelp.UTF8StringHandle pchHeaderName, byte[] pHeaderValueBuffer, uint unBufferSize) { return default(bool); }

		public static bool ISteamHTTP_GetHTTPResponseBodySize(HTTPRequestHandle hRequest, out uint unBodySize) { unBodySize = default(uint); return default(bool); }

		public static bool ISteamHTTP_GetHTTPResponseBodyData(HTTPRequestHandle hRequest, byte[] pBodyDataBuffer, uint unBufferSize) { return default(bool); }

		public static bool ISteamHTTP_GetHTTPStreamingResponseBodyData(HTTPRequestHandle hRequest, uint cOffset, byte[] pBodyDataBuffer, uint unBufferSize) { return default(bool); }

		public static bool ISteamHTTP_ReleaseHTTPRequest(HTTPRequestHandle hRequest) { return default(bool); }

		public static bool ISteamHTTP_GetHTTPDownloadProgressPct(HTTPRequestHandle hRequest, out float pflPercentOut) { pflPercentOut = default(float); return default(bool); }

		public static bool ISteamHTTP_SetHTTPRequestRawPostBody(HTTPRequestHandle hRequest, InteropHelp.UTF8StringHandle pchContentType, byte[] pubBody, uint unBodyLen) { return default(bool); }

		public static uint ISteamHTTP_CreateCookieContainer(bool bAllowResponsesToModify) { return default(uint); }

		public static bool ISteamHTTP_ReleaseCookieContainer(HTTPCookieContainerHandle hCookieContainer) { return default(bool); }

		public static bool ISteamHTTP_SetCookie(HTTPCookieContainerHandle hCookieContainer, InteropHelp.UTF8StringHandle pchHost, InteropHelp.UTF8StringHandle pchUrl, InteropHelp.UTF8StringHandle pchCookie) { return default(bool); }

		public static bool ISteamHTTP_SetHTTPRequestCookieContainer(HTTPRequestHandle hRequest, HTTPCookieContainerHandle hCookieContainer) { return default(bool); }

		public static bool ISteamHTTP_SetHTTPRequestUserAgentInfo(HTTPRequestHandle hRequest, InteropHelp.UTF8StringHandle pchUserAgentInfo) { return default(bool); }

		public static bool ISteamHTTP_SetHTTPRequestRequiresVerifiedCertificate(HTTPRequestHandle hRequest, bool bRequireVerifiedCertificate) { return default(bool); }

		public static bool ISteamHTTP_SetHTTPRequestAbsoluteTimeoutMS(HTTPRequestHandle hRequest, uint unMilliseconds) { return default(bool); }

		public static bool ISteamHTTP_GetHTTPRequestWasTimedOut(HTTPRequestHandle hRequest, out bool pbWasTimedOut) { pbWasTimedOut = default(bool); return default(bool); }

		public static EResult ISteamInventory_GetResultStatus(SteamInventoryResult_t resultHandle) { return default(EResult); }

		public static bool ISteamInventory_GetResultItems(SteamInventoryResult_t resultHandle, SteamItemDetails_t[] pOutItemsArray, ref uint punOutItemsArraySize) { return default(bool); }

		public static bool ISteamInventory_GetResultItemProperty(SteamInventoryResult_t resultHandle, uint unItemIndex, InteropHelp.UTF8StringHandle pchPropertyName, IntPtr pchValueBuffer, ref uint punValueBufferSizeOut) { return default(bool); }

		public static uint ISteamInventory_GetResultTimestamp(SteamInventoryResult_t resultHandle) { return default(uint); }

		public static bool ISteamInventory_CheckResultSteamID(SteamInventoryResult_t resultHandle, CSteamID steamIDExpected) { return default(bool); }

		public static void ISteamInventory_DestroyResult(SteamInventoryResult_t resultHandle) {}

		public static bool ISteamInventory_GetAllItems(out SteamInventoryResult_t pResultHandle) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamInventory_GetItemsByID(out SteamInventoryResult_t pResultHandle, SteamItemInstanceID_t[] pInstanceIDs, uint unCountInstanceIDs) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamInventory_SerializeResult(SteamInventoryResult_t resultHandle, byte[] pOutBuffer, out uint punOutBufferSize) { punOutBufferSize = default(uint); return default(bool); }

		public static bool ISteamInventory_DeserializeResult(out SteamInventoryResult_t pOutResultHandle, byte[] pBuffer, uint unBufferSize, bool bRESERVED_MUST_BE_FALSE) { pOutResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamInventory_GenerateItems(out SteamInventoryResult_t pResultHandle, SteamItemDef_t[] pArrayItemDefs, uint[] punArrayQuantity, uint unArrayLength) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamInventory_GrantPromoItems(out SteamInventoryResult_t pResultHandle) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamInventory_AddPromoItem(out SteamInventoryResult_t pResultHandle, SteamItemDef_t itemDef) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamInventory_AddPromoItems(out SteamInventoryResult_t pResultHandle, SteamItemDef_t[] pArrayItemDefs, uint unArrayLength) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamInventory_ConsumeItem(out SteamInventoryResult_t pResultHandle, SteamItemInstanceID_t itemConsume, uint unQuantity) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamInventory_ExchangeItems(out SteamInventoryResult_t pResultHandle, SteamItemDef_t[] pArrayGenerate, uint[] punArrayGenerateQuantity, uint unArrayGenerateLength, SteamItemInstanceID_t[] pArrayDestroy, uint[] punArrayDestroyQuantity, uint unArrayDestroyLength) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamInventory_TransferItemQuantity(out SteamInventoryResult_t pResultHandle, SteamItemInstanceID_t itemIdSource, uint unQuantity, SteamItemInstanceID_t itemIdDest) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static void ISteamInventory_SendItemDropHeartbeat() {}

		public static bool ISteamInventory_TriggerItemDrop(out SteamInventoryResult_t pResultHandle, SteamItemDef_t dropListDefinition) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamInventory_TradeItems(out SteamInventoryResult_t pResultHandle, CSteamID steamIDTradePartner, SteamItemInstanceID_t[] pArrayGive, uint[] pArrayGiveQuantity, uint nArrayGiveLength, SteamItemInstanceID_t[] pArrayGet, uint[] pArrayGetQuantity, uint nArrayGetLength) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamInventory_LoadItemDefinitions() { return default(bool); }

		public static bool ISteamInventory_GetItemDefinitionIDs(SteamItemDef_t[] pItemDefIDs, out uint punItemDefIDsArraySize) { punItemDefIDsArraySize = default(uint); return default(bool); }

		public static bool ISteamInventory_GetItemDefinitionProperty(SteamItemDef_t iDefinition, InteropHelp.UTF8StringHandle pchPropertyName, IntPtr pchValueBuffer, ref uint punValueBufferSizeOut) { return default(bool); }

		public static ulong ISteamInventory_RequestEligiblePromoItemDefinitionsIDs(CSteamID steamID) { return default(ulong); }

		public static bool ISteamInventory_GetEligiblePromoItemDefinitionIDs(CSteamID steamID, SteamItemDef_t[] pItemDefIDs, ref uint punItemDefIDsArraySize) { return default(bool); }

		public static int ISteamMatchmaking_GetFavoriteGameCount() { return default(int); }

		public static bool ISteamMatchmaking_GetFavoriteGame(int iGame, out AppId_t pnAppID, out uint pnIP, out ushort pnConnPort, out ushort pnQueryPort, out uint punFlags, out uint pRTime32LastPlayedOnServer) { pnAppID = default(AppId_t); pnIP = default(uint); pnConnPort = default(ushort); pnQueryPort = default(ushort); punFlags = default(uint); pRTime32LastPlayedOnServer = default(uint); return default(bool); }

		public static int ISteamMatchmaking_AddFavoriteGame(AppId_t nAppID, uint nIP, ushort nConnPort, ushort nQueryPort, uint unFlags, uint rTime32LastPlayedOnServer) { return default(int); }

		public static bool ISteamMatchmaking_RemoveFavoriteGame(AppId_t nAppID, uint nIP, ushort nConnPort, ushort nQueryPort, uint unFlags) { return default(bool); }

		public static ulong ISteamMatchmaking_RequestLobbyList() { return default(ulong); }

		public static void ISteamMatchmaking_AddRequestLobbyListStringFilter(InteropHelp.UTF8StringHandle pchKeyToMatch, InteropHelp.UTF8StringHandle pchValueToMatch, ELobbyComparison eComparisonType) {}

		public static void ISteamMatchmaking_AddRequestLobbyListNumericalFilter(InteropHelp.UTF8StringHandle pchKeyToMatch, int nValueToMatch, ELobbyComparison eComparisonType) {}

		public static void ISteamMatchmaking_AddRequestLobbyListNearValueFilter(InteropHelp.UTF8StringHandle pchKeyToMatch, int nValueToBeCloseTo) {}

		public static void ISteamMatchmaking_AddRequestLobbyListFilterSlotsAvailable(int nSlotsAvailable) {}

		public static void ISteamMatchmaking_AddRequestLobbyListDistanceFilter(ELobbyDistanceFilter eLobbyDistanceFilter) {}

		public static void ISteamMatchmaking_AddRequestLobbyListResultCountFilter(int cMaxResults) {}

		public static void ISteamMatchmaking_AddRequestLobbyListCompatibleMembersFilter(CSteamID steamIDLobby) {}

		public static ulong ISteamMatchmaking_GetLobbyByIndex(int iLobby) { return default(ulong); }

		public static ulong ISteamMatchmaking_CreateLobby(ELobbyType eLobbyType, int cMaxMembers) { return default(ulong); }

		public static ulong ISteamMatchmaking_JoinLobby(CSteamID steamIDLobby) { return default(ulong); }

		public static void ISteamMatchmaking_LeaveLobby(CSteamID steamIDLobby) {}

		public static bool ISteamMatchmaking_InviteUserToLobby(CSteamID steamIDLobby, CSteamID steamIDInvitee) { return default(bool); }

		public static int ISteamMatchmaking_GetNumLobbyMembers(CSteamID steamIDLobby) { return default(int); }

		public static ulong ISteamMatchmaking_GetLobbyMemberByIndex(CSteamID steamIDLobby, int iMember) { return default(ulong); }

		public static IntPtr ISteamMatchmaking_GetLobbyData(CSteamID steamIDLobby, InteropHelp.UTF8StringHandle pchKey) { return default(IntPtr); }

		public static bool ISteamMatchmaking_SetLobbyData(CSteamID steamIDLobby, InteropHelp.UTF8StringHandle pchKey, InteropHelp.UTF8StringHandle pchValue) { return default(bool); }

		public static int ISteamMatchmaking_GetLobbyDataCount(CSteamID steamIDLobby) { return default(int); }

		public static bool ISteamMatchmaking_GetLobbyDataByIndex(CSteamID steamIDLobby, int iLobbyData, IntPtr pchKey, int cchKeyBufferSize, IntPtr pchValue, int cchValueBufferSize) { return default(bool); }

		public static bool ISteamMatchmaking_DeleteLobbyData(CSteamID steamIDLobby, InteropHelp.UTF8StringHandle pchKey) { return default(bool); }

		public static IntPtr ISteamMatchmaking_GetLobbyMemberData(CSteamID steamIDLobby, CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchKey) { return default(IntPtr); }

		public static void ISteamMatchmaking_SetLobbyMemberData(CSteamID steamIDLobby, InteropHelp.UTF8StringHandle pchKey, InteropHelp.UTF8StringHandle pchValue) {}

		public static bool ISteamMatchmaking_SendLobbyChatMsg(CSteamID steamIDLobby, byte[] pvMsgBody, int cubMsgBody) { return default(bool); }

		public static int ISteamMatchmaking_GetLobbyChatEntry(CSteamID steamIDLobby, int iChatID, out CSteamID pSteamIDUser, byte[] pvData, int cubData, out EChatEntryType peChatEntryType) { pSteamIDUser = default(CSteamID); peChatEntryType = default(EChatEntryType); return default(int); }

		public static bool ISteamMatchmaking_RequestLobbyData(CSteamID steamIDLobby) { return default(bool); }

		public static void ISteamMatchmaking_SetLobbyGameServer(CSteamID steamIDLobby, uint unGameServerIP, ushort unGameServerPort, CSteamID steamIDGameServer) {}

		public static bool ISteamMatchmaking_GetLobbyGameServer(CSteamID steamIDLobby, out uint punGameServerIP, out ushort punGameServerPort, out CSteamID psteamIDGameServer) { punGameServerIP = default(uint); punGameServerPort = default(ushort); psteamIDGameServer = default(CSteamID); return default(bool); }

		public static bool ISteamMatchmaking_SetLobbyMemberLimit(CSteamID steamIDLobby, int cMaxMembers) { return default(bool); }

		public static int ISteamMatchmaking_GetLobbyMemberLimit(CSteamID steamIDLobby) { return default(int); }

		public static bool ISteamMatchmaking_SetLobbyType(CSteamID steamIDLobby, ELobbyType eLobbyType) { return default(bool); }

		public static bool ISteamMatchmaking_SetLobbyJoinable(CSteamID steamIDLobby, bool bLobbyJoinable) { return default(bool); }

		public static ulong ISteamMatchmaking_GetLobbyOwner(CSteamID steamIDLobby) { return default(ulong); }

		public static bool ISteamMatchmaking_SetLobbyOwner(CSteamID steamIDLobby, CSteamID steamIDNewOwner) { return default(bool); }

		public static bool ISteamMatchmaking_SetLinkedLobby(CSteamID steamIDLobby, CSteamID steamIDLobbyDependent) { return default(bool); }

		public static IntPtr ISteamMatchmakingServers_RequestInternetServerList(AppId_t iApp, IntPtr ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { return default(IntPtr); }

		public static IntPtr ISteamMatchmakingServers_RequestLANServerList(AppId_t iApp, IntPtr pRequestServersResponse) { return default(IntPtr); }

		public static IntPtr ISteamMatchmakingServers_RequestFriendsServerList(AppId_t iApp, IntPtr ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { return default(IntPtr); }

		public static IntPtr ISteamMatchmakingServers_RequestFavoritesServerList(AppId_t iApp, IntPtr ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { return default(IntPtr); }

		public static IntPtr ISteamMatchmakingServers_RequestHistoryServerList(AppId_t iApp, IntPtr ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { return default(IntPtr); }

		public static IntPtr ISteamMatchmakingServers_RequestSpectatorServerList(AppId_t iApp, IntPtr ppchFilters, uint nFilters, IntPtr pRequestServersResponse) { return default(IntPtr); }

		public static void ISteamMatchmakingServers_ReleaseRequest(HServerListRequest hServerListRequest) {}

		public static IntPtr ISteamMatchmakingServers_GetServerDetails(HServerListRequest hRequest, int iServer) { return default(IntPtr); }

		public static void ISteamMatchmakingServers_CancelQuery(HServerListRequest hRequest) {}

		public static void ISteamMatchmakingServers_RefreshQuery(HServerListRequest hRequest) {}

		public static bool ISteamMatchmakingServers_IsRefreshing(HServerListRequest hRequest) { return default(bool); }

		public static int ISteamMatchmakingServers_GetServerCount(HServerListRequest hRequest) { return default(int); }

		public static void ISteamMatchmakingServers_RefreshServer(HServerListRequest hRequest, int iServer) {}

		public static int ISteamMatchmakingServers_PingServer(uint unIP, ushort usPort, IntPtr pRequestServersResponse) { return default(int); }

		public static int ISteamMatchmakingServers_PlayerDetails(uint unIP, ushort usPort, IntPtr pRequestServersResponse) { return default(int); }

		public static int ISteamMatchmakingServers_ServerRules(uint unIP, ushort usPort, IntPtr pRequestServersResponse) { return default(int); }

		public static void ISteamMatchmakingServers_CancelServerQuery(HServerQuery hServerQuery) {}

		public static bool ISteamMusic_BIsEnabled() { return default(bool); }

		public static bool ISteamMusic_BIsPlaying() { return default(bool); }

		public static AudioPlayback_Status ISteamMusic_GetPlaybackStatus() { return default(AudioPlayback_Status); }

		public static void ISteamMusic_Play() {}

		public static void ISteamMusic_Pause() {}

		public static void ISteamMusic_PlayPrevious() {}

		public static void ISteamMusic_PlayNext() {}

		public static void ISteamMusic_SetVolume(float flVolume) {}

		public static float ISteamMusic_GetVolume() { return default(float); }

		public static bool ISteamMusicRemote_RegisterSteamMusicRemote(InteropHelp.UTF8StringHandle pchName) { return default(bool); }

		public static bool ISteamMusicRemote_DeregisterSteamMusicRemote() { return default(bool); }

		public static bool ISteamMusicRemote_BIsCurrentMusicRemote() { return default(bool); }

		public static bool ISteamMusicRemote_BActivationSuccess(bool bValue) { return default(bool); }

		public static bool ISteamMusicRemote_SetDisplayName(InteropHelp.UTF8StringHandle pchDisplayName) { return default(bool); }

		public static bool ISteamMusicRemote_SetPNGIcon_64x64(byte[] pvBuffer, uint cbBufferLength) { return default(bool); }

		public static bool ISteamMusicRemote_EnablePlayPrevious(bool bValue) { return default(bool); }

		public static bool ISteamMusicRemote_EnablePlayNext(bool bValue) { return default(bool); }

		public static bool ISteamMusicRemote_EnableShuffled(bool bValue) { return default(bool); }

		public static bool ISteamMusicRemote_EnableLooped(bool bValue) { return default(bool); }

		public static bool ISteamMusicRemote_EnableQueue(bool bValue) { return default(bool); }

		public static bool ISteamMusicRemote_EnablePlaylists(bool bValue) { return default(bool); }

		public static bool ISteamMusicRemote_UpdatePlaybackStatus(AudioPlayback_Status nStatus) { return default(bool); }

		public static bool ISteamMusicRemote_UpdateShuffled(bool bValue) { return default(bool); }

		public static bool ISteamMusicRemote_UpdateLooped(bool bValue) { return default(bool); }

		public static bool ISteamMusicRemote_UpdateVolume(float flValue) { return default(bool); }

		public static bool ISteamMusicRemote_CurrentEntryWillChange() { return default(bool); }

		public static bool ISteamMusicRemote_CurrentEntryIsAvailable(bool bAvailable) { return default(bool); }

		public static bool ISteamMusicRemote_UpdateCurrentEntryText(InteropHelp.UTF8StringHandle pchText) { return default(bool); }

		public static bool ISteamMusicRemote_UpdateCurrentEntryElapsedSeconds(int nValue) { return default(bool); }

		public static bool ISteamMusicRemote_UpdateCurrentEntryCoverArt(byte[] pvBuffer, uint cbBufferLength) { return default(bool); }

		public static bool ISteamMusicRemote_CurrentEntryDidChange() { return default(bool); }

		public static bool ISteamMusicRemote_QueueWillChange() { return default(bool); }

		public static bool ISteamMusicRemote_ResetQueueEntries() { return default(bool); }

		public static bool ISteamMusicRemote_SetQueueEntry(int nID, int nPosition, InteropHelp.UTF8StringHandle pchEntryText) { return default(bool); }

		public static bool ISteamMusicRemote_SetCurrentQueueEntry(int nID) { return default(bool); }

		public static bool ISteamMusicRemote_QueueDidChange() { return default(bool); }

		public static bool ISteamMusicRemote_PlaylistWillChange() { return default(bool); }

		public static bool ISteamMusicRemote_ResetPlaylistEntries() { return default(bool); }

		public static bool ISteamMusicRemote_SetPlaylistEntry(int nID, int nPosition, InteropHelp.UTF8StringHandle pchEntryText) { return default(bool); }

		public static bool ISteamMusicRemote_SetCurrentPlaylistEntry(int nID) { return default(bool); }

		public static bool ISteamMusicRemote_PlaylistDidChange() { return default(bool); }

		public static bool ISteamNetworking_SendP2PPacket(CSteamID steamIDRemote, byte[] pubData, uint cubData, EP2PSend eP2PSendType, int nChannel) { return default(bool); }

		public static bool ISteamNetworking_IsP2PPacketAvailable(out uint pcubMsgSize, int nChannel) { pcubMsgSize = default(uint); return default(bool); }

		public static bool ISteamNetworking_ReadP2PPacket(byte[] pubDest, uint cubDest, out uint pcubMsgSize, out CSteamID psteamIDRemote, int nChannel) { pcubMsgSize = default(uint); psteamIDRemote = default(CSteamID); return default(bool); }

		public static bool ISteamNetworking_AcceptP2PSessionWithUser(CSteamID steamIDRemote) { return default(bool); }

		public static bool ISteamNetworking_CloseP2PSessionWithUser(CSteamID steamIDRemote) { return default(bool); }

		public static bool ISteamNetworking_CloseP2PChannelWithUser(CSteamID steamIDRemote, int nChannel) { return default(bool); }

		public static bool ISteamNetworking_GetP2PSessionState(CSteamID steamIDRemote, out P2PSessionState_t pConnectionState) { pConnectionState = default(P2PSessionState_t); return default(bool); }

		public static bool ISteamNetworking_AllowP2PPacketRelay(bool bAllow) { return default(bool); }

		public static uint ISteamNetworking_CreateListenSocket(int nVirtualP2PPort, uint nIP, ushort nPort, bool bAllowUseOfPacketRelay) { return default(uint); }

		public static uint ISteamNetworking_CreateP2PConnectionSocket(CSteamID steamIDTarget, int nVirtualPort, int nTimeoutSec, bool bAllowUseOfPacketRelay) { return default(uint); }

		public static uint ISteamNetworking_CreateConnectionSocket(uint nIP, ushort nPort, int nTimeoutSec) { return default(uint); }

		public static bool ISteamNetworking_DestroySocket(SNetSocket_t hSocket, bool bNotifyRemoteEnd) { return default(bool); }

		public static bool ISteamNetworking_DestroyListenSocket(SNetListenSocket_t hSocket, bool bNotifyRemoteEnd) { return default(bool); }

		public static bool ISteamNetworking_SendDataOnSocket(SNetSocket_t hSocket, byte[] pubData, uint cubData, bool bReliable) { return default(bool); }

		public static bool ISteamNetworking_IsDataAvailableOnSocket(SNetSocket_t hSocket, out uint pcubMsgSize) { pcubMsgSize = default(uint); return default(bool); }

		public static bool ISteamNetworking_RetrieveDataFromSocket(SNetSocket_t hSocket, byte[] pubDest, uint cubDest, out uint pcubMsgSize) { pcubMsgSize = default(uint); return default(bool); }

		public static bool ISteamNetworking_IsDataAvailable(SNetListenSocket_t hListenSocket, out uint pcubMsgSize, out SNetSocket_t phSocket) { pcubMsgSize = default(uint); phSocket = default(SNetSocket_t); return default(bool); }

		public static bool ISteamNetworking_RetrieveData(SNetListenSocket_t hListenSocket, byte[] pubDest, uint cubDest, out uint pcubMsgSize, out SNetSocket_t phSocket) { pcubMsgSize = default(uint); phSocket = default(SNetSocket_t); return default(bool); }

		public static bool ISteamNetworking_GetSocketInfo(SNetSocket_t hSocket, out CSteamID pSteamIDRemote, out int peSocketStatus, out uint punIPRemote, out ushort punPortRemote) { pSteamIDRemote = default(CSteamID); peSocketStatus = default(int); punIPRemote = default(uint); punPortRemote = default(ushort); return default(bool); }

		public static bool ISteamNetworking_GetListenSocketInfo(SNetListenSocket_t hListenSocket, out uint pnIP, out ushort pnPort) { pnIP = default(uint); pnPort = default(ushort); return default(bool); }

		public static ESNetSocketConnectionType ISteamNetworking_GetSocketConnectionType(SNetSocket_t hSocket) { return default(ESNetSocketConnectionType); }

		public static int ISteamNetworking_GetMaxPacketSize(SNetSocket_t hSocket) { return default(int); }

		public static bool ISteamRemoteStorage_FileWrite(InteropHelp.UTF8StringHandle pchFile, byte[] pvData, int cubData) { return default(bool); }

		public static int ISteamRemoteStorage_FileRead(InteropHelp.UTF8StringHandle pchFile, byte[] pvData, int cubDataToRead) { return default(int); }

		public static ulong ISteamRemoteStorage_FileWriteAsync(InteropHelp.UTF8StringHandle pchFile, byte[] pvData, uint cubData) { return default(ulong); }

		public static ulong ISteamRemoteStorage_FileReadAsync(InteropHelp.UTF8StringHandle pchFile, uint nOffset, uint cubToRead) { return default(ulong); }

		public static bool ISteamRemoteStorage_FileReadAsyncComplete(SteamAPICall_t hReadCall, byte[] pvBuffer, uint cubToRead) { return default(bool); }

		public static bool ISteamRemoteStorage_FileForget(InteropHelp.UTF8StringHandle pchFile) { return default(bool); }

		public static bool ISteamRemoteStorage_FileDelete(InteropHelp.UTF8StringHandle pchFile) { return default(bool); }

		public static ulong ISteamRemoteStorage_FileShare(InteropHelp.UTF8StringHandle pchFile) { return default(ulong); }

		public static bool ISteamRemoteStorage_SetSyncPlatforms(InteropHelp.UTF8StringHandle pchFile, ERemoteStoragePlatform eRemoteStoragePlatform) { return default(bool); }

		public static ulong ISteamRemoteStorage_FileWriteStreamOpen(InteropHelp.UTF8StringHandle pchFile) { return default(ulong); }

		public static bool ISteamRemoteStorage_FileWriteStreamWriteChunk(UGCFileWriteStreamHandle_t writeHandle, byte[] pvData, int cubData) { return default(bool); }

		public static bool ISteamRemoteStorage_FileWriteStreamClose(UGCFileWriteStreamHandle_t writeHandle) { return default(bool); }

		public static bool ISteamRemoteStorage_FileWriteStreamCancel(UGCFileWriteStreamHandle_t writeHandle) { return default(bool); }

		public static bool ISteamRemoteStorage_FileExists(InteropHelp.UTF8StringHandle pchFile) { return default(bool); }

		public static bool ISteamRemoteStorage_FilePersisted(InteropHelp.UTF8StringHandle pchFile) { return default(bool); }

		public static int ISteamRemoteStorage_GetFileSize(InteropHelp.UTF8StringHandle pchFile) { return default(int); }

		public static long ISteamRemoteStorage_GetFileTimestamp(InteropHelp.UTF8StringHandle pchFile) { return default(long); }

		public static ERemoteStoragePlatform ISteamRemoteStorage_GetSyncPlatforms(InteropHelp.UTF8StringHandle pchFile) { return default(ERemoteStoragePlatform); }

		public static int ISteamRemoteStorage_GetFileCount() { return default(int); }

		public static IntPtr ISteamRemoteStorage_GetFileNameAndSize(int iFile, out int pnFileSizeInBytes) { pnFileSizeInBytes = default(int); return default(IntPtr); }

		public static bool ISteamRemoteStorage_GetQuota(out ulong pnTotalBytes, out ulong puAvailableBytes) { pnTotalBytes = default(ulong); puAvailableBytes = default(ulong); return default(bool); }

		public static bool ISteamRemoteStorage_IsCloudEnabledForAccount() { return default(bool); }

		public static bool ISteamRemoteStorage_IsCloudEnabledForApp() { return default(bool); }

		public static void ISteamRemoteStorage_SetCloudEnabledForApp(bool bEnabled) {}

		public static ulong ISteamRemoteStorage_UGCDownload(UGCHandle_t hContent, uint unPriority) { return default(ulong); }

		public static bool ISteamRemoteStorage_GetUGCDownloadProgress(UGCHandle_t hContent, out int pnBytesDownloaded, out int pnBytesExpected) { pnBytesDownloaded = default(int); pnBytesExpected = default(int); return default(bool); }

		public static bool ISteamRemoteStorage_GetUGCDetails(UGCHandle_t hContent, out AppId_t pnAppID, out IntPtr ppchName, out int pnFileSizeInBytes, out CSteamID pSteamIDOwner) { pnAppID = default(AppId_t); ppchName = default(IntPtr); pnFileSizeInBytes = default(int); pSteamIDOwner = default(CSteamID); return default(bool); }

		public static int ISteamRemoteStorage_UGCRead(UGCHandle_t hContent, byte[] pvData, int cubDataToRead, uint cOffset, EUGCReadAction eAction) { return default(int); }

		public static int ISteamRemoteStorage_GetCachedUGCCount() { return default(int); }

		public static ulong ISteamRemoteStorage_GetCachedUGCHandle(int iCachedContent) { return default(ulong); }

		public static ulong ISteamRemoteStorage_PublishWorkshopFile(InteropHelp.UTF8StringHandle pchFile, InteropHelp.UTF8StringHandle pchPreviewFile, AppId_t nConsumerAppId, InteropHelp.UTF8StringHandle pchTitle, InteropHelp.UTF8StringHandle pchDescription, ERemoteStoragePublishedFileVisibility eVisibility, IntPtr pTags, EWorkshopFileType eWorkshopFileType) { return default(ulong); }

		public static ulong ISteamRemoteStorage_CreatePublishedFileUpdateRequest(PublishedFileId_t unPublishedFileId) { return default(ulong); }

		public static bool ISteamRemoteStorage_UpdatePublishedFileFile(PublishedFileUpdateHandle_t updateHandle, InteropHelp.UTF8StringHandle pchFile) { return default(bool); }

		public static bool ISteamRemoteStorage_UpdatePublishedFilePreviewFile(PublishedFileUpdateHandle_t updateHandle, InteropHelp.UTF8StringHandle pchPreviewFile) { return default(bool); }

		public static bool ISteamRemoteStorage_UpdatePublishedFileTitle(PublishedFileUpdateHandle_t updateHandle, InteropHelp.UTF8StringHandle pchTitle) { return default(bool); }

		public static bool ISteamRemoteStorage_UpdatePublishedFileDescription(PublishedFileUpdateHandle_t updateHandle, InteropHelp.UTF8StringHandle pchDescription) { return default(bool); }

		public static bool ISteamRemoteStorage_UpdatePublishedFileVisibility(PublishedFileUpdateHandle_t updateHandle, ERemoteStoragePublishedFileVisibility eVisibility) { return default(bool); }

		public static bool ISteamRemoteStorage_UpdatePublishedFileTags(PublishedFileUpdateHandle_t updateHandle, IntPtr pTags) { return default(bool); }

		public static ulong ISteamRemoteStorage_CommitPublishedFileUpdate(PublishedFileUpdateHandle_t updateHandle) { return default(ulong); }

		public static ulong ISteamRemoteStorage_GetPublishedFileDetails(PublishedFileId_t unPublishedFileId, uint unMaxSecondsOld) { return default(ulong); }

		public static ulong ISteamRemoteStorage_DeletePublishedFile(PublishedFileId_t unPublishedFileId) { return default(ulong); }

		public static ulong ISteamRemoteStorage_EnumerateUserPublishedFiles(uint unStartIndex) { return default(ulong); }

		public static ulong ISteamRemoteStorage_SubscribePublishedFile(PublishedFileId_t unPublishedFileId) { return default(ulong); }

		public static ulong ISteamRemoteStorage_EnumerateUserSubscribedFiles(uint unStartIndex) { return default(ulong); }

		public static ulong ISteamRemoteStorage_UnsubscribePublishedFile(PublishedFileId_t unPublishedFileId) { return default(ulong); }

		public static bool ISteamRemoteStorage_UpdatePublishedFileSetChangeDescription(PublishedFileUpdateHandle_t updateHandle, InteropHelp.UTF8StringHandle pchChangeDescription) { return default(bool); }

		public static ulong ISteamRemoteStorage_GetPublishedItemVoteDetails(PublishedFileId_t unPublishedFileId) { return default(ulong); }

		public static ulong ISteamRemoteStorage_UpdateUserPublishedItemVote(PublishedFileId_t unPublishedFileId, bool bVoteUp) { return default(ulong); }

		public static ulong ISteamRemoteStorage_GetUserPublishedItemVoteDetails(PublishedFileId_t unPublishedFileId) { return default(ulong); }

		public static ulong ISteamRemoteStorage_EnumerateUserSharedWorkshopFiles(CSteamID steamId, uint unStartIndex, IntPtr pRequiredTags, IntPtr pExcludedTags) { return default(ulong); }

		public static ulong ISteamRemoteStorage_PublishVideo(EWorkshopVideoProvider eVideoProvider, InteropHelp.UTF8StringHandle pchVideoAccount, InteropHelp.UTF8StringHandle pchVideoIdentifier, InteropHelp.UTF8StringHandle pchPreviewFile, AppId_t nConsumerAppId, InteropHelp.UTF8StringHandle pchTitle, InteropHelp.UTF8StringHandle pchDescription, ERemoteStoragePublishedFileVisibility eVisibility, IntPtr pTags) { return default(ulong); }

		public static ulong ISteamRemoteStorage_SetUserPublishedFileAction(PublishedFileId_t unPublishedFileId, EWorkshopFileAction eAction) { return default(ulong); }

		public static ulong ISteamRemoteStorage_EnumeratePublishedFilesByUserAction(EWorkshopFileAction eAction, uint unStartIndex) { return default(ulong); }

		public static ulong ISteamRemoteStorage_EnumeratePublishedWorkshopFiles(EWorkshopEnumerationType eEnumerationType, uint unStartIndex, uint unCount, uint unDays, IntPtr pTags, IntPtr pUserTags) { return default(ulong); }

		public static ulong ISteamRemoteStorage_UGCDownloadToLocation(UGCHandle_t hContent, InteropHelp.UTF8StringHandle pchLocation, uint unPriority) { return default(ulong); }

		public static uint ISteamScreenshots_WriteScreenshot(byte[] pubRGB, uint cubRGB, int nWidth, int nHeight) { return default(uint); }

		public static uint ISteamScreenshots_AddScreenshotToLibrary(InteropHelp.UTF8StringHandle pchFilename, InteropHelp.UTF8StringHandle pchThumbnailFilename, int nWidth, int nHeight) { return default(uint); }

		public static void ISteamScreenshots_TriggerScreenshot() {}

		public static void ISteamScreenshots_HookScreenshots(bool bHook) {}

		public static bool ISteamScreenshots_SetLocation(ScreenshotHandle hScreenshot, InteropHelp.UTF8StringHandle pchLocation) { return default(bool); }

		public static bool ISteamScreenshots_TagUser(ScreenshotHandle hScreenshot, CSteamID steamID) { return default(bool); }

		public static bool ISteamScreenshots_TagPublishedFile(ScreenshotHandle hScreenshot, PublishedFileId_t unPublishedFileID) { return default(bool); }

		public static bool ISteamScreenshots_IsScreenshotsHooked() { return default(bool); }

		public static uint ISteamScreenshots_AddVRScreenshotToLibrary(EVRScreenshotType eType, InteropHelp.UTF8StringHandle pchFilename, InteropHelp.UTF8StringHandle pchVRFilename) { return default(uint); }

		public static ulong ISteamUGC_CreateQueryUserUGCRequest(AccountID_t unAccountID, EUserUGCList eListType, EUGCMatchingUGCType eMatchingUGCType, EUserUGCListSortOrder eSortOrder, AppId_t nCreatorAppID, AppId_t nConsumerAppID, uint unPage) { return default(ulong); }

		public static ulong ISteamUGC_CreateQueryAllUGCRequest(EUGCQuery eQueryType, EUGCMatchingUGCType eMatchingeMatchingUGCTypeFileType, AppId_t nCreatorAppID, AppId_t nConsumerAppID, uint unPage) { return default(ulong); }

		public static ulong ISteamUGC_CreateQueryUGCDetailsRequest(PublishedFileId_t[] pvecPublishedFileID, uint unNumPublishedFileIDs) { return default(ulong); }

		public static ulong ISteamUGC_SendQueryUGCRequest(UGCQueryHandle_t handle) { return default(ulong); }

		public static bool ISteamUGC_GetQueryUGCResult(UGCQueryHandle_t handle, uint index, out SteamUGCDetails_t pDetails) { pDetails = default(SteamUGCDetails_t); return default(bool); }

		public static bool ISteamUGC_GetQueryUGCPreviewURL(UGCQueryHandle_t handle, uint index, IntPtr pchURL, uint cchURLSize) { return default(bool); }

		public static bool ISteamUGC_GetQueryUGCMetadata(UGCQueryHandle_t handle, uint index, IntPtr pchMetadata, uint cchMetadatasize) { return default(bool); }

		public static bool ISteamUGC_GetQueryUGCChildren(UGCQueryHandle_t handle, uint index, PublishedFileId_t[] pvecPublishedFileID, uint cMaxEntries) { return default(bool); }

		public static bool ISteamUGC_GetQueryUGCStatistic(UGCQueryHandle_t handle, uint index, EItemStatistic eStatType, out ulong pStatValue) { pStatValue = default(ulong); return default(bool); }

		public static uint ISteamUGC_GetQueryUGCNumAdditionalPreviews(UGCQueryHandle_t handle, uint index) { return default(uint); }

		public static bool ISteamUGC_GetQueryUGCAdditionalPreview(UGCQueryHandle_t handle, uint index, uint previewIndex, IntPtr pchURLOrVideoID, uint cchURLSize, IntPtr pchOriginalFileName, uint cchOriginalFileNameSize, out EItemPreviewType pPreviewType) { pPreviewType = default(EItemPreviewType); return default(bool); }

		public static uint ISteamUGC_GetQueryUGCNumKeyValueTags(UGCQueryHandle_t handle, uint index) { return default(uint); }

		public static bool ISteamUGC_GetQueryUGCKeyValueTag(UGCQueryHandle_t handle, uint index, uint keyValueTagIndex, IntPtr pchKey, uint cchKeySize, IntPtr pchValue, uint cchValueSize) { return default(bool); }

		public static bool ISteamUGC_ReleaseQueryUGCRequest(UGCQueryHandle_t handle) { return default(bool); }

		public static bool ISteamUGC_AddRequiredTag(UGCQueryHandle_t handle, InteropHelp.UTF8StringHandle pTagName) { return default(bool); }

		public static bool ISteamUGC_AddExcludedTag(UGCQueryHandle_t handle, InteropHelp.UTF8StringHandle pTagName) { return default(bool); }

		public static bool ISteamUGC_SetReturnOnlyIDs(UGCQueryHandle_t handle, bool bReturnOnlyIDs) { return default(bool); }

		public static bool ISteamUGC_SetReturnKeyValueTags(UGCQueryHandle_t handle, bool bReturnKeyValueTags) { return default(bool); }

		public static bool ISteamUGC_SetReturnLongDescription(UGCQueryHandle_t handle, bool bReturnLongDescription) { return default(bool); }

		public static bool ISteamUGC_SetReturnMetadata(UGCQueryHandle_t handle, bool bReturnMetadata) { return default(bool); }

		public static bool ISteamUGC_SetReturnChildren(UGCQueryHandle_t handle, bool bReturnChildren) { return default(bool); }

		public static bool ISteamUGC_SetReturnAdditionalPreviews(UGCQueryHandle_t handle, bool bReturnAdditionalPreviews) { return default(bool); }

		public static bool ISteamUGC_SetReturnTotalOnly(UGCQueryHandle_t handle, bool bReturnTotalOnly) { return default(bool); }

		public static bool ISteamUGC_SetReturnPlaytimeStats(UGCQueryHandle_t handle, uint unDays) { return default(bool); }

		public static bool ISteamUGC_SetLanguage(UGCQueryHandle_t handle, InteropHelp.UTF8StringHandle pchLanguage) { return default(bool); }

		public static bool ISteamUGC_SetAllowCachedResponse(UGCQueryHandle_t handle, uint unMaxAgeSeconds) { return default(bool); }

		public static bool ISteamUGC_SetCloudFileNameFilter(UGCQueryHandle_t handle, InteropHelp.UTF8StringHandle pMatchCloudFileName) { return default(bool); }

		public static bool ISteamUGC_SetMatchAnyTag(UGCQueryHandle_t handle, bool bMatchAnyTag) { return default(bool); }

		public static bool ISteamUGC_SetSearchText(UGCQueryHandle_t handle, InteropHelp.UTF8StringHandle pSearchText) { return default(bool); }

		public static bool ISteamUGC_SetRankedByTrendDays(UGCQueryHandle_t handle, uint unDays) { return default(bool); }

		public static bool ISteamUGC_AddRequiredKeyValueTag(UGCQueryHandle_t handle, InteropHelp.UTF8StringHandle pKey, InteropHelp.UTF8StringHandle pValue) { return default(bool); }

		public static ulong ISteamUGC_RequestUGCDetails(PublishedFileId_t nPublishedFileID, uint unMaxAgeSeconds) { return default(ulong); }

		public static ulong ISteamUGC_CreateItem(AppId_t nConsumerAppId, EWorkshopFileType eFileType) { return default(ulong); }

		public static ulong ISteamUGC_StartItemUpdate(AppId_t nConsumerAppId, PublishedFileId_t nPublishedFileID) { return default(ulong); }

		public static bool ISteamUGC_SetItemTitle(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchTitle) { return default(bool); }

		public static bool ISteamUGC_SetItemDescription(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchDescription) { return default(bool); }

		public static bool ISteamUGC_SetItemUpdateLanguage(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchLanguage) { return default(bool); }

		public static bool ISteamUGC_SetItemMetadata(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchMetaData) { return default(bool); }

		public static bool ISteamUGC_SetItemVisibility(UGCUpdateHandle_t handle, ERemoteStoragePublishedFileVisibility eVisibility) { return default(bool); }

		public static bool ISteamUGC_SetItemTags(UGCUpdateHandle_t updateHandle, IntPtr pTags) { return default(bool); }

		public static bool ISteamUGC_SetItemContent(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pszContentFolder) { return default(bool); }

		public static bool ISteamUGC_SetItemPreview(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pszPreviewFile) { return default(bool); }

		public static bool ISteamUGC_RemoveItemKeyValueTags(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchKey) { return default(bool); }

		public static bool ISteamUGC_AddItemKeyValueTag(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchKey, InteropHelp.UTF8StringHandle pchValue) { return default(bool); }

		public static bool ISteamUGC_AddItemPreviewFile(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pszPreviewFile, EItemPreviewType type) { return default(bool); }

		public static bool ISteamUGC_AddItemPreviewVideo(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pszVideoID) { return default(bool); }

		public static bool ISteamUGC_UpdateItemPreviewFile(UGCUpdateHandle_t handle, uint index, InteropHelp.UTF8StringHandle pszPreviewFile) { return default(bool); }

		public static bool ISteamUGC_UpdateItemPreviewVideo(UGCUpdateHandle_t handle, uint index, InteropHelp.UTF8StringHandle pszVideoID) { return default(bool); }

		public static bool ISteamUGC_RemoveItemPreview(UGCUpdateHandle_t handle, uint index) { return default(bool); }

		public static ulong ISteamUGC_SubmitItemUpdate(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchChangeNote) { return default(ulong); }

		public static EItemUpdateStatus ISteamUGC_GetItemUpdateProgress(UGCUpdateHandle_t handle, out ulong punBytesProcessed, out ulong punBytesTotal) { punBytesProcessed = default(ulong); punBytesTotal = default(ulong); return default(EItemUpdateStatus); }

		public static ulong ISteamUGC_SetUserItemVote(PublishedFileId_t nPublishedFileID, bool bVoteUp) { return default(ulong); }

		public static ulong ISteamUGC_GetUserItemVote(PublishedFileId_t nPublishedFileID) { return default(ulong); }

		public static ulong ISteamUGC_AddItemToFavorites(AppId_t nAppId, PublishedFileId_t nPublishedFileID) { return default(ulong); }

		public static ulong ISteamUGC_RemoveItemFromFavorites(AppId_t nAppId, PublishedFileId_t nPublishedFileID) { return default(ulong); }

		public static ulong ISteamUGC_SubscribeItem(PublishedFileId_t nPublishedFileID) { return default(ulong); }

		public static ulong ISteamUGC_UnsubscribeItem(PublishedFileId_t nPublishedFileID) { return default(ulong); }

		public static uint ISteamUGC_GetNumSubscribedItems() { return default(uint); }

		public static uint ISteamUGC_GetSubscribedItems(PublishedFileId_t[] pvecPublishedFileID, uint cMaxEntries) { return default(uint); }

		public static uint ISteamUGC_GetItemState(PublishedFileId_t nPublishedFileID) { return default(uint); }

		public static bool ISteamUGC_GetItemInstallInfo(PublishedFileId_t nPublishedFileID, out ulong punSizeOnDisk, IntPtr pchFolder, uint cchFolderSize, out uint punTimeStamp) { punSizeOnDisk = default(ulong); punTimeStamp = default(uint); return default(bool); }

		public static bool ISteamUGC_GetItemDownloadInfo(PublishedFileId_t nPublishedFileID, out ulong punBytesDownloaded, out ulong punBytesTotal) { punBytesDownloaded = default(ulong); punBytesTotal = default(ulong); return default(bool); }

		public static bool ISteamUGC_DownloadItem(PublishedFileId_t nPublishedFileID, bool bHighPriority) { return default(bool); }

		public static bool ISteamUGC_BInitWorkshopForGameServer(DepotId_t unWorkshopDepotID, InteropHelp.UTF8StringHandle pszFolder) { return default(bool); }

		public static void ISteamUGC_SuspendDownloads(bool bSuspend) {}

		public static ulong ISteamUGC_StartPlaytimeTracking(PublishedFileId_t[] pvecPublishedFileID, uint unNumPublishedFileIDs) { return default(ulong); }

		public static ulong ISteamUGC_StopPlaytimeTracking(PublishedFileId_t[] pvecPublishedFileID, uint unNumPublishedFileIDs) { return default(ulong); }

		public static ulong ISteamUGC_StopPlaytimeTrackingForAllItems() { return default(ulong); }

		public static ulong ISteamUGC_AddDependency(PublishedFileId_t nParentPublishedFileID, PublishedFileId_t nChildPublishedFileID) { return default(ulong); }

		public static ulong ISteamUGC_RemoveDependency(PublishedFileId_t nParentPublishedFileID, PublishedFileId_t nChildPublishedFileID) { return default(ulong); }

		public static ulong ISteamUnifiedMessages_SendMethod(InteropHelp.UTF8StringHandle pchServiceMethod, byte[] pRequestBuffer, uint unRequestBufferSize, ulong unContext) { return default(ulong); }

		public static bool ISteamUnifiedMessages_GetMethodResponseInfo(ClientUnifiedMessageHandle hHandle, out uint punResponseSize, out EResult peResult) { punResponseSize = default(uint); peResult = default(EResult); return default(bool); }

		public static bool ISteamUnifiedMessages_GetMethodResponseData(ClientUnifiedMessageHandle hHandle, byte[] pResponseBuffer, uint unResponseBufferSize, bool bAutoRelease) { return default(bool); }

		public static bool ISteamUnifiedMessages_ReleaseMethod(ClientUnifiedMessageHandle hHandle) { return default(bool); }

		public static bool ISteamUnifiedMessages_SendNotification(InteropHelp.UTF8StringHandle pchServiceNotification, byte[] pNotificationBuffer, uint unNotificationBufferSize) { return default(bool); }

		public static int ISteamUser_GetHSteamUser() { return default(int); }

		public static bool ISteamUser_BLoggedOn() { return default(bool); }

		public static ulong ISteamUser_GetSteamID() { return default(ulong); }

		public static int ISteamUser_InitiateGameConnection(byte[] pAuthBlob, int cbMaxAuthBlob, CSteamID steamIDGameServer, uint unIPServer, ushort usPortServer, bool bSecure) { return default(int); }

		public static void ISteamUser_TerminateGameConnection(uint unIPServer, ushort usPortServer) {}

		public static void ISteamUser_TrackAppUsageEvent(CGameID gameID, int eAppUsageEvent, InteropHelp.UTF8StringHandle pchExtraInfo) {}

		public static bool ISteamUser_GetUserDataFolder(IntPtr pchBuffer, int cubBuffer) { return default(bool); }

		public static void ISteamUser_StartVoiceRecording() {}

		public static void ISteamUser_StopVoiceRecording() {}

		public static EVoiceResult ISteamUser_GetAvailableVoice(out uint pcbCompressed, IntPtr pcbUncompressed_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated) { pcbCompressed = default(uint); return default(EVoiceResult); }

		public static EVoiceResult ISteamUser_GetVoice(bool bWantCompressed, byte[] pDestBuffer, uint cbDestBufferSize, out uint nBytesWritten, bool bWantUncompressed_Deprecated, IntPtr pUncompressedDestBuffer_Deprecated, uint cbUncompressedDestBufferSize_Deprecated, IntPtr nUncompressBytesWritten_Deprecated, uint nUncompressedVoiceDesiredSampleRate_Deprecated) { nBytesWritten = default(uint); return default(EVoiceResult); }

		public static EVoiceResult ISteamUser_DecompressVoice(byte[] pCompressed, uint cbCompressed, byte[] pDestBuffer, uint cbDestBufferSize, out uint nBytesWritten, uint nDesiredSampleRate) { nBytesWritten = default(uint); return default(EVoiceResult); }

		public static uint ISteamUser_GetVoiceOptimalSampleRate() { return default(uint); }

		public static uint ISteamUser_GetAuthSessionTicket(byte[] pTicket, int cbMaxTicket, out uint pcbTicket) { pcbTicket = default(uint); return default(uint); }

		public static EBeginAuthSessionResult ISteamUser_BeginAuthSession(byte[] pAuthTicket, int cbAuthTicket, CSteamID steamID) { return default(EBeginAuthSessionResult); }

		public static void ISteamUser_EndAuthSession(CSteamID steamID) {}

		public static void ISteamUser_CancelAuthTicket(HAuthTicket hAuthTicket) {}

		public static EUserHasLicenseForAppResult ISteamUser_UserHasLicenseForApp(CSteamID steamID, AppId_t appID) { return default(EUserHasLicenseForAppResult); }

		public static bool ISteamUser_BIsBehindNAT() { return default(bool); }

		public static void ISteamUser_AdvertiseGame(CSteamID steamIDGameServer, uint unIPServer, ushort usPortServer) {}

		public static ulong ISteamUser_RequestEncryptedAppTicket(byte[] pDataToInclude, int cbDataToInclude) { return default(ulong); }

		public static bool ISteamUser_GetEncryptedAppTicket(byte[] pTicket, int cbMaxTicket, out uint pcbTicket) { pcbTicket = default(uint); return default(bool); }

		public static int ISteamUser_GetGameBadgeLevel(int nSeries, bool bFoil) { return default(int); }

		public static int ISteamUser_GetPlayerSteamLevel() { return default(int); }

		public static ulong ISteamUser_RequestStoreAuthURL(InteropHelp.UTF8StringHandle pchRedirectURL) { return default(ulong); }

		public static bool ISteamUser_BIsPhoneVerified() { return default(bool); }

		public static bool ISteamUser_BIsTwoFactorEnabled() { return default(bool); }

		public static bool ISteamUser_BIsPhoneIdentifying() { return default(bool); }

		public static bool ISteamUser_BIsPhoneRequiringVerification() { return default(bool); }

		public static ulong ISteamUser_GetDurationControl() { return default(ulong); }

		public static bool ISteamUserStats_RequestCurrentStats() { return default(bool); }

		public static bool ISteamUserStats_GetStat(InteropHelp.UTF8StringHandle pchName, out int pData) { pData = default(int); return default(bool); }

		public static bool ISteamUserStats_GetStat_(InteropHelp.UTF8StringHandle pchName, out float pData) { pData = default(float); return default(bool); }

		public static bool ISteamUserStats_SetStat(InteropHelp.UTF8StringHandle pchName, int nData) { return default(bool); }

		public static bool ISteamUserStats_SetStat_(InteropHelp.UTF8StringHandle pchName, float fData) { return default(bool); }

		public static bool ISteamUserStats_UpdateAvgRateStat(InteropHelp.UTF8StringHandle pchName, float flCountThisSession, double dSessionLength) { return default(bool); }

		public static bool ISteamUserStats_GetAchievement(InteropHelp.UTF8StringHandle pchName, out bool pbAchieved) { pbAchieved = default(bool); return default(bool); }

		public static bool ISteamUserStats_SetAchievement(InteropHelp.UTF8StringHandle pchName) { return default(bool); }

		public static bool ISteamUserStats_ClearAchievement(InteropHelp.UTF8StringHandle pchName) { return default(bool); }

		public static bool ISteamUserStats_GetAchievementAndUnlockTime(InteropHelp.UTF8StringHandle pchName, out bool pbAchieved, out uint punUnlockTime) { pbAchieved = default(bool); punUnlockTime = default(uint); return default(bool); }

		public static bool ISteamUserStats_StoreStats() { return default(bool); }

		public static int ISteamUserStats_GetAchievementIcon(InteropHelp.UTF8StringHandle pchName) { return default(int); }

		public static IntPtr ISteamUserStats_GetAchievementDisplayAttribute(InteropHelp.UTF8StringHandle pchName, InteropHelp.UTF8StringHandle pchKey) { return default(IntPtr); }

		public static bool ISteamUserStats_IndicateAchievementProgress(InteropHelp.UTF8StringHandle pchName, uint nCurProgress, uint nMaxProgress) { return default(bool); }

		public static uint ISteamUserStats_GetNumAchievements() { return default(uint); }

		public static IntPtr ISteamUserStats_GetAchievementName(uint iAchievement) { return default(IntPtr); }

		public static ulong ISteamUserStats_RequestUserStats(CSteamID steamIDUser) { return default(ulong); }

		public static bool ISteamUserStats_GetUserStat(CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchName, out int pData) { pData = default(int); return default(bool); }

		public static bool ISteamUserStats_GetUserStat_(CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchName, out float pData) { pData = default(float); return default(bool); }

		public static bool ISteamUserStats_GetUserAchievement(CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchName, out bool pbAchieved) { pbAchieved = default(bool); return default(bool); }

		public static bool ISteamUserStats_GetUserAchievementAndUnlockTime(CSteamID steamIDUser, InteropHelp.UTF8StringHandle pchName, out bool pbAchieved, out uint punUnlockTime) { pbAchieved = default(bool); punUnlockTime = default(uint); return default(bool); }

		public static bool ISteamUserStats_ResetAllStats(bool bAchievementsToo) { return default(bool); }

		public static ulong ISteamUserStats_FindOrCreateLeaderboard(InteropHelp.UTF8StringHandle pchLeaderboardName, ELeaderboardSortMethod eLeaderboardSortMethod, ELeaderboardDisplayType eLeaderboardDisplayType) { return default(ulong); }

		public static ulong ISteamUserStats_FindLeaderboard(InteropHelp.UTF8StringHandle pchLeaderboardName) { return default(ulong); }

		public static IntPtr ISteamUserStats_GetLeaderboardName(SteamLeaderboard_t hSteamLeaderboard) { return default(IntPtr); }

		public static int ISteamUserStats_GetLeaderboardEntryCount(SteamLeaderboard_t hSteamLeaderboard) { return default(int); }

		public static ELeaderboardSortMethod ISteamUserStats_GetLeaderboardSortMethod(SteamLeaderboard_t hSteamLeaderboard) { return default(ELeaderboardSortMethod); }

		public static ELeaderboardDisplayType ISteamUserStats_GetLeaderboardDisplayType(SteamLeaderboard_t hSteamLeaderboard) { return default(ELeaderboardDisplayType); }

		public static ulong ISteamUserStats_DownloadLeaderboardEntries(SteamLeaderboard_t hSteamLeaderboard, ELeaderboardDataRequest eLeaderboardDataRequest, int nRangeStart, int nRangeEnd) { return default(ulong); }

		public static ulong ISteamUserStats_DownloadLeaderboardEntriesForUsers(SteamLeaderboard_t hSteamLeaderboard, CSteamID[] prgUsers, int cUsers) { return default(ulong); }

		public static bool ISteamUserStats_GetDownloadedLeaderboardEntry(SteamLeaderboardEntries_t hSteamLeaderboardEntries, int index, out LeaderboardEntry_t pLeaderboardEntry, int[] pDetails, int cDetailsMax) { pLeaderboardEntry = default(LeaderboardEntry_t); return default(bool); }

		public static ulong ISteamUserStats_UploadLeaderboardScore(SteamLeaderboard_t hSteamLeaderboard, ELeaderboardUploadScoreMethod eLeaderboardUploadScoreMethod, int nScore, int[] pScoreDetails, int cScoreDetailsCount) { return default(ulong); }

		public static ulong ISteamUserStats_AttachLeaderboardUGC(SteamLeaderboard_t hSteamLeaderboard, UGCHandle_t hUGC) { return default(ulong); }

		public static ulong ISteamUserStats_GetNumberOfCurrentPlayers() { return default(ulong); }

		public static ulong ISteamUserStats_RequestGlobalAchievementPercentages() { return default(ulong); }

		public static int ISteamUserStats_GetMostAchievedAchievementInfo(IntPtr pchName, uint unNameBufLen, out float pflPercent, out bool pbAchieved) { pflPercent = default(float); pbAchieved = default(bool); return default(int); }

		public static int ISteamUserStats_GetNextMostAchievedAchievementInfo(int iIteratorPrevious, IntPtr pchName, uint unNameBufLen, out float pflPercent, out bool pbAchieved) { pflPercent = default(float); pbAchieved = default(bool); return default(int); }

		public static bool ISteamUserStats_GetAchievementAchievedPercent(InteropHelp.UTF8StringHandle pchName, out float pflPercent) { pflPercent = default(float); return default(bool); }

		public static ulong ISteamUserStats_RequestGlobalStats(int nHistoryDays) { return default(ulong); }

		public static bool ISteamUserStats_GetGlobalStat(InteropHelp.UTF8StringHandle pchStatName, out long pData) { pData = default(long); return default(bool); }

		public static bool ISteamUserStats_GetGlobalStat_(InteropHelp.UTF8StringHandle pchStatName, out double pData) { pData = default(double); return default(bool); }

		public static int ISteamUserStats_GetGlobalStatHistory(InteropHelp.UTF8StringHandle pchStatName, long[] pData, uint cubData) { return default(int); }

		public static int ISteamUserStats_GetGlobalStatHistory_(InteropHelp.UTF8StringHandle pchStatName, double[] pData, uint cubData) { return default(int); }

		public static uint ISteamUtils_GetSecondsSinceAppActive() { return default(uint); }

		public static uint ISteamUtils_GetSecondsSinceComputerActive() { return default(uint); }

		public static EUniverse ISteamUtils_GetConnectedUniverse() { return default(EUniverse); }

		public static uint ISteamUtils_GetServerRealTime() { return default(uint); }

		public static IntPtr ISteamUtils_GetIPCountry() { return default(IntPtr); }

		public static bool ISteamUtils_GetImageSize(int iImage, out uint pnWidth, out uint pnHeight) { pnWidth = default(uint); pnHeight = default(uint); return default(bool); }

		public static bool ISteamUtils_GetImageRGBA(int iImage, byte[] pubDest, int nDestBufferSize) { return default(bool); }

		public static bool ISteamUtils_GetCSERIPPort(out uint unIP, out ushort usPort) { unIP = default(uint); usPort = default(ushort); return default(bool); }

		public static byte ISteamUtils_GetCurrentBatteryPower() { return default(byte); }

		public static uint ISteamUtils_GetAppID() { return default(uint); }

		public static void ISteamUtils_SetOverlayNotificationPosition(ENotificationPosition eNotificationPosition) {}

		public static bool ISteamUtils_IsAPICallCompleted(SteamAPICall_t hSteamAPICall, out bool pbFailed) { pbFailed = default(bool); return default(bool); }

		public static ESteamAPICallFailure ISteamUtils_GetAPICallFailureReason(SteamAPICall_t hSteamAPICall) { return default(ESteamAPICallFailure); }

		public static bool ISteamUtils_GetAPICallResult(SteamAPICall_t hSteamAPICall, IntPtr pCallback, int cubCallback, int iCallbackExpected, out bool pbFailed) { pbFailed = default(bool); return default(bool); }

		public static uint ISteamUtils_GetIPCCallCount() { return default(uint); }

		public static void ISteamUtils_SetWarningMessageHook(SteamAPIWarningMessageHook_t pFunction) {}

		public static bool ISteamUtils_IsOverlayEnabled() { return default(bool); }

		public static bool ISteamUtils_BOverlayNeedsPresent() { return default(bool); }

		public static ulong ISteamUtils_CheckFileSignature(InteropHelp.UTF8StringHandle szFileName) { return default(ulong); }

		public static bool ISteamUtils_ShowGamepadTextInput(EGamepadTextInputMode eInputMode, EGamepadTextInputLineMode eLineInputMode, InteropHelp.UTF8StringHandle pchDescription, uint unCharMax, InteropHelp.UTF8StringHandle pchExistingText) { return default(bool); }

		public static uint ISteamUtils_GetEnteredGamepadTextLength() { return default(uint); }

		public static bool ISteamUtils_GetEnteredGamepadTextInput(IntPtr pchText, uint cchText) { return default(bool); }

		public static IntPtr ISteamUtils_GetSteamUILanguage() { return default(IntPtr); }

		public static bool ISteamUtils_IsSteamRunningInVR() { return default(bool); }

		public static void ISteamUtils_SetOverlayNotificationInset(int nHorizontalInset, int nVerticalInset) {}

		public static bool ISteamUtils_IsSteamInBigPictureMode() { return default(bool); }

		public static void ISteamUtils_StartVRDashboard() {}

		public static bool ISteamUtils_IsVRHeadsetStreamingEnabled() { return default(bool); }

		public static void ISteamUtils_SetVRHeadsetStreamingEnabled(bool bEnabled) {}

		public static bool ISteamUtils_IsSteamChinaLauncher() { return default(bool); }

		public static void ISteamVideo_GetVideoURL(AppId_t unVideoAppID) {}

		public static bool ISteamVideo_IsBroadcasting(out int pnNumViewers) { pnNumViewers = default(int); return default(bool); }

		public static void ISteamVideo_GetOPFSettings(AppId_t unVideoAppID) {}

		public static bool ISteamVideo_GetOPFStringForApp(AppId_t unVideoAppID, IntPtr pchBuffer, ref int pnBufferSize) { return default(bool); }

		public static uint ISteamGameServerHTTP_CreateHTTPRequest(EHTTPMethod eHTTPRequestMethod, InteropHelp.UTF8StringHandle pchAbsoluteURL) { return default(uint); }

		public static bool ISteamGameServerHTTP_SetHTTPRequestContextValue(HTTPRequestHandle hRequest, ulong ulContextValue) { return default(bool); }

		public static bool ISteamGameServerHTTP_SetHTTPRequestNetworkActivityTimeout(HTTPRequestHandle hRequest, uint unTimeoutSeconds) { return default(bool); }

		public static bool ISteamGameServerHTTP_SetHTTPRequestHeaderValue(HTTPRequestHandle hRequest, InteropHelp.UTF8StringHandle pchHeaderName, InteropHelp.UTF8StringHandle pchHeaderValue) { return default(bool); }

		public static bool ISteamGameServerHTTP_SetHTTPRequestGetOrPostParameter(HTTPRequestHandle hRequest, InteropHelp.UTF8StringHandle pchParamName, InteropHelp.UTF8StringHandle pchParamValue) { return default(bool); }

		public static bool ISteamGameServerHTTP_SendHTTPRequest(HTTPRequestHandle hRequest, out SteamAPICall_t pCallHandle) { pCallHandle = default(SteamAPICall_t); return default(bool); }

		public static bool ISteamGameServerHTTP_SendHTTPRequestAndStreamResponse(HTTPRequestHandle hRequest, out SteamAPICall_t pCallHandle) { pCallHandle = default(SteamAPICall_t); return default(bool); }

		public static bool ISteamGameServerHTTP_DeferHTTPRequest(HTTPRequestHandle hRequest) { return default(bool); }

		public static bool ISteamGameServerHTTP_PrioritizeHTTPRequest(HTTPRequestHandle hRequest) { return default(bool); }

		public static bool ISteamGameServerHTTP_GetHTTPResponseHeaderSize(HTTPRequestHandle hRequest, InteropHelp.UTF8StringHandle pchHeaderName, out uint unResponseHeaderSize) { unResponseHeaderSize = default(uint); return default(bool); }

		public static bool ISteamGameServerHTTP_GetHTTPResponseHeaderValue(HTTPRequestHandle hRequest, InteropHelp.UTF8StringHandle pchHeaderName, byte[] pHeaderValueBuffer, uint unBufferSize) { return default(bool); }

		public static bool ISteamGameServerHTTP_GetHTTPResponseBodySize(HTTPRequestHandle hRequest, out uint unBodySize) { unBodySize = default(uint); return default(bool); }

		public static bool ISteamGameServerHTTP_GetHTTPResponseBodyData(HTTPRequestHandle hRequest, byte[] pBodyDataBuffer, uint unBufferSize) { return default(bool); }

		public static bool ISteamGameServerHTTP_GetHTTPStreamingResponseBodyData(HTTPRequestHandle hRequest, uint cOffset, byte[] pBodyDataBuffer, uint unBufferSize) { return default(bool); }

		public static bool ISteamGameServerHTTP_ReleaseHTTPRequest(HTTPRequestHandle hRequest) { return default(bool); }

		public static bool ISteamGameServerHTTP_GetHTTPDownloadProgressPct(HTTPRequestHandle hRequest, out float pflPercentOut) { pflPercentOut = default(float); return default(bool); }

		public static bool ISteamGameServerHTTP_SetHTTPRequestRawPostBody(HTTPRequestHandle hRequest, InteropHelp.UTF8StringHandle pchContentType, byte[] pubBody, uint unBodyLen) { return default(bool); }

		public static uint ISteamGameServerHTTP_CreateCookieContainer(bool bAllowResponsesToModify) { return default(uint); }

		public static bool ISteamGameServerHTTP_ReleaseCookieContainer(HTTPCookieContainerHandle hCookieContainer) { return default(bool); }

		public static bool ISteamGameServerHTTP_SetCookie(HTTPCookieContainerHandle hCookieContainer, InteropHelp.UTF8StringHandle pchHost, InteropHelp.UTF8StringHandle pchUrl, InteropHelp.UTF8StringHandle pchCookie) { return default(bool); }

		public static bool ISteamGameServerHTTP_SetHTTPRequestCookieContainer(HTTPRequestHandle hRequest, HTTPCookieContainerHandle hCookieContainer) { return default(bool); }

		public static bool ISteamGameServerHTTP_SetHTTPRequestUserAgentInfo(HTTPRequestHandle hRequest, InteropHelp.UTF8StringHandle pchUserAgentInfo) { return default(bool); }

		public static bool ISteamGameServerHTTP_SetHTTPRequestRequiresVerifiedCertificate(HTTPRequestHandle hRequest, bool bRequireVerifiedCertificate) { return default(bool); }

		public static bool ISteamGameServerHTTP_SetHTTPRequestAbsoluteTimeoutMS(HTTPRequestHandle hRequest, uint unMilliseconds) { return default(bool); }

		public static bool ISteamGameServerHTTP_GetHTTPRequestWasTimedOut(HTTPRequestHandle hRequest, out bool pbWasTimedOut) { pbWasTimedOut = default(bool); return default(bool); }

		public static EResult ISteamGameServerInventory_GetResultStatus(SteamInventoryResult_t resultHandle) { return default(EResult); }

		public static bool ISteamGameServerInventory_GetResultItems(SteamInventoryResult_t resultHandle, SteamItemDetails_t[] pOutItemsArray, ref uint punOutItemsArraySize) { return default(bool); }

		public static bool ISteamGameServerInventory_GetResultItemProperty(SteamInventoryResult_t resultHandle, uint unItemIndex, InteropHelp.UTF8StringHandle pchPropertyName, IntPtr pchValueBuffer, ref uint punValueBufferSizeOut) { return default(bool); }

		public static uint ISteamGameServerInventory_GetResultTimestamp(SteamInventoryResult_t resultHandle) { return default(uint); }

		public static bool ISteamGameServerInventory_CheckResultSteamID(SteamInventoryResult_t resultHandle, CSteamID steamIDExpected) { return default(bool); }

		public static void ISteamGameServerInventory_DestroyResult(SteamInventoryResult_t resultHandle) {}

		public static bool ISteamGameServerInventory_GetAllItems(out SteamInventoryResult_t pResultHandle) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamGameServerInventory_GetItemsByID(out SteamInventoryResult_t pResultHandle, SteamItemInstanceID_t[] pInstanceIDs, uint unCountInstanceIDs) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamGameServerInventory_SerializeResult(SteamInventoryResult_t resultHandle, byte[] pOutBuffer, out uint punOutBufferSize) { punOutBufferSize = default(uint); return default(bool); }

		public static bool ISteamGameServerInventory_DeserializeResult(out SteamInventoryResult_t pOutResultHandle, byte[] pBuffer, uint unBufferSize, bool bRESERVED_MUST_BE_FALSE) { pOutResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamGameServerInventory_GenerateItems(out SteamInventoryResult_t pResultHandle, SteamItemDef_t[] pArrayItemDefs, uint[] punArrayQuantity, uint unArrayLength) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamGameServerInventory_GrantPromoItems(out SteamInventoryResult_t pResultHandle) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamGameServerInventory_AddPromoItem(out SteamInventoryResult_t pResultHandle, SteamItemDef_t itemDef) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamGameServerInventory_AddPromoItems(out SteamInventoryResult_t pResultHandle, SteamItemDef_t[] pArrayItemDefs, uint unArrayLength) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamGameServerInventory_ConsumeItem(out SteamInventoryResult_t pResultHandle, SteamItemInstanceID_t itemConsume, uint unQuantity) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamGameServerInventory_ExchangeItems(out SteamInventoryResult_t pResultHandle, SteamItemDef_t[] pArrayGenerate, uint[] punArrayGenerateQuantity, uint unArrayGenerateLength, SteamItemInstanceID_t[] pArrayDestroy, uint[] punArrayDestroyQuantity, uint unArrayDestroyLength) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamGameServerInventory_TransferItemQuantity(out SteamInventoryResult_t pResultHandle, SteamItemInstanceID_t itemIdSource, uint unQuantity, SteamItemInstanceID_t itemIdDest) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static void ISteamGameServerInventory_SendItemDropHeartbeat() {}

		public static bool ISteamGameServerInventory_TriggerItemDrop(out SteamInventoryResult_t pResultHandle, SteamItemDef_t dropListDefinition) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamGameServerInventory_TradeItems(out SteamInventoryResult_t pResultHandle, CSteamID steamIDTradePartner, SteamItemInstanceID_t[] pArrayGive, uint[] pArrayGiveQuantity, uint nArrayGiveLength, SteamItemInstanceID_t[] pArrayGet, uint[] pArrayGetQuantity, uint nArrayGetLength) { pResultHandle = default(SteamInventoryResult_t); return default(bool); }

		public static bool ISteamGameServerInventory_LoadItemDefinitions() { return default(bool); }

		public static bool ISteamGameServerInventory_GetItemDefinitionIDs(SteamItemDef_t[] pItemDefIDs, out uint punItemDefIDsArraySize) { punItemDefIDsArraySize = default(uint); return default(bool); }

		public static bool ISteamGameServerInventory_GetItemDefinitionProperty(SteamItemDef_t iDefinition, InteropHelp.UTF8StringHandle pchPropertyName, IntPtr pchValueBuffer, ref uint punValueBufferSizeOut) { return default(bool); }

		public static ulong ISteamGameServerInventory_RequestEligiblePromoItemDefinitionsIDs(CSteamID steamID) { return default(ulong); }

		public static bool ISteamGameServerInventory_GetEligiblePromoItemDefinitionIDs(CSteamID steamID, SteamItemDef_t[] pItemDefIDs, ref uint punItemDefIDsArraySize) { return default(bool); }

		public static bool ISteamGameServerNetworking_SendP2PPacket(CSteamID steamIDRemote, byte[] pubData, uint cubData, EP2PSend eP2PSendType, int nChannel) { return default(bool); }

		public static bool ISteamGameServerNetworking_IsP2PPacketAvailable(out uint pcubMsgSize, int nChannel) { pcubMsgSize = default(uint); return default(bool); }

		public static bool ISteamGameServerNetworking_ReadP2PPacket(byte[] pubDest, uint cubDest, out uint pcubMsgSize, out CSteamID psteamIDRemote, int nChannel) { pcubMsgSize = default(uint); psteamIDRemote = default(CSteamID); return default(bool); }

		public static bool ISteamGameServerNetworking_AcceptP2PSessionWithUser(CSteamID steamIDRemote) { return default(bool); }

		public static bool ISteamGameServerNetworking_CloseP2PSessionWithUser(CSteamID steamIDRemote) { return default(bool); }

		public static bool ISteamGameServerNetworking_CloseP2PChannelWithUser(CSteamID steamIDRemote, int nChannel) { return default(bool); }

		public static bool ISteamGameServerNetworking_GetP2PSessionState(CSteamID steamIDRemote, out P2PSessionState_t pConnectionState) { pConnectionState = default(P2PSessionState_t); return default(bool); }

		public static bool ISteamGameServerNetworking_AllowP2PPacketRelay(bool bAllow) { return default(bool); }

		public static uint ISteamGameServerNetworking_CreateListenSocket(int nVirtualP2PPort, uint nIP, ushort nPort, bool bAllowUseOfPacketRelay) { return default(uint); }

		public static uint ISteamGameServerNetworking_CreateP2PConnectionSocket(CSteamID steamIDTarget, int nVirtualPort, int nTimeoutSec, bool bAllowUseOfPacketRelay) { return default(uint); }

		public static uint ISteamGameServerNetworking_CreateConnectionSocket(uint nIP, ushort nPort, int nTimeoutSec) { return default(uint); }

		public static bool ISteamGameServerNetworking_DestroySocket(SNetSocket_t hSocket, bool bNotifyRemoteEnd) { return default(bool); }

		public static bool ISteamGameServerNetworking_DestroyListenSocket(SNetListenSocket_t hSocket, bool bNotifyRemoteEnd) { return default(bool); }

		public static bool ISteamGameServerNetworking_SendDataOnSocket(SNetSocket_t hSocket, byte[] pubData, uint cubData, bool bReliable) { return default(bool); }

		public static bool ISteamGameServerNetworking_IsDataAvailableOnSocket(SNetSocket_t hSocket, out uint pcubMsgSize) { pcubMsgSize = default(uint); return default(bool); }

		public static bool ISteamGameServerNetworking_RetrieveDataFromSocket(SNetSocket_t hSocket, byte[] pubDest, uint cubDest, out uint pcubMsgSize) { pcubMsgSize = default(uint); return default(bool); }

		public static bool ISteamGameServerNetworking_IsDataAvailable(SNetListenSocket_t hListenSocket, out uint pcubMsgSize, out SNetSocket_t phSocket) { pcubMsgSize = default(uint); phSocket = default(SNetSocket_t); return default(bool); }

		public static bool ISteamGameServerNetworking_RetrieveData(SNetListenSocket_t hListenSocket, byte[] pubDest, uint cubDest, out uint pcubMsgSize, out SNetSocket_t phSocket) { pcubMsgSize = default(uint); phSocket = default(SNetSocket_t); return default(bool); }

		public static bool ISteamGameServerNetworking_GetSocketInfo(SNetSocket_t hSocket, out CSteamID pSteamIDRemote, out int peSocketStatus, out uint punIPRemote, out ushort punPortRemote) { pSteamIDRemote = default(CSteamID); peSocketStatus = default(int); punIPRemote = default(uint); punPortRemote = default(ushort); return default(bool); }

		public static bool ISteamGameServerNetworking_GetListenSocketInfo(SNetListenSocket_t hListenSocket, out uint pnIP, out ushort pnPort) { pnIP = default(uint); pnPort = default(ushort); return default(bool); }

		public static ESNetSocketConnectionType ISteamGameServerNetworking_GetSocketConnectionType(SNetSocket_t hSocket) { return default(ESNetSocketConnectionType); }

		public static int ISteamGameServerNetworking_GetMaxPacketSize(SNetSocket_t hSocket) { return default(int); }

		public static ulong ISteamGameServerUGC_CreateQueryUserUGCRequest(AccountID_t unAccountID, EUserUGCList eListType, EUGCMatchingUGCType eMatchingUGCType, EUserUGCListSortOrder eSortOrder, AppId_t nCreatorAppID, AppId_t nConsumerAppID, uint unPage) { return default(ulong); }

		public static ulong ISteamGameServerUGC_CreateQueryAllUGCRequest(EUGCQuery eQueryType, EUGCMatchingUGCType eMatchingeMatchingUGCTypeFileType, AppId_t nCreatorAppID, AppId_t nConsumerAppID, uint unPage) { return default(ulong); }

		public static ulong ISteamGameServerUGC_CreateQueryUGCDetailsRequest(PublishedFileId_t[] pvecPublishedFileID, uint unNumPublishedFileIDs) { return default(ulong); }

		public static ulong ISteamGameServerUGC_SendQueryUGCRequest(UGCQueryHandle_t handle) { return default(ulong); }

		public static bool ISteamGameServerUGC_GetQueryUGCResult(UGCQueryHandle_t handle, uint index, out SteamUGCDetails_t pDetails) { pDetails = default(SteamUGCDetails_t); return default(bool); }

		public static bool ISteamGameServerUGC_GetQueryUGCPreviewURL(UGCQueryHandle_t handle, uint index, IntPtr pchURL, uint cchURLSize) { return default(bool); }

		public static bool ISteamGameServerUGC_GetQueryUGCMetadata(UGCQueryHandle_t handle, uint index, IntPtr pchMetadata, uint cchMetadatasize) { return default(bool); }

		public static bool ISteamGameServerUGC_GetQueryUGCChildren(UGCQueryHandle_t handle, uint index, PublishedFileId_t[] pvecPublishedFileID, uint cMaxEntries) { return default(bool); }

		public static bool ISteamGameServerUGC_GetQueryUGCStatistic(UGCQueryHandle_t handle, uint index, EItemStatistic eStatType, out ulong pStatValue) { pStatValue = default(ulong); return default(bool); }

		public static uint ISteamGameServerUGC_GetQueryUGCNumAdditionalPreviews(UGCQueryHandle_t handle, uint index) { return default(uint); }

		public static bool ISteamGameServerUGC_GetQueryUGCAdditionalPreview(UGCQueryHandle_t handle, uint index, uint previewIndex, IntPtr pchURLOrVideoID, uint cchURLSize, IntPtr pchOriginalFileName, uint cchOriginalFileNameSize, out EItemPreviewType pPreviewType) { pPreviewType = default(EItemPreviewType); return default(bool); }

		public static uint ISteamGameServerUGC_GetQueryUGCNumKeyValueTags(UGCQueryHandle_t handle, uint index) { return default(uint); }

		public static bool ISteamGameServerUGC_GetQueryUGCKeyValueTag(UGCQueryHandle_t handle, uint index, uint keyValueTagIndex, IntPtr pchKey, uint cchKeySize, IntPtr pchValue, uint cchValueSize) { return default(bool); }

		public static bool ISteamGameServerUGC_ReleaseQueryUGCRequest(UGCQueryHandle_t handle) { return default(bool); }

		public static bool ISteamGameServerUGC_AddRequiredTag(UGCQueryHandle_t handle, InteropHelp.UTF8StringHandle pTagName) { return default(bool); }

		public static bool ISteamGameServerUGC_AddExcludedTag(UGCQueryHandle_t handle, InteropHelp.UTF8StringHandle pTagName) { return default(bool); }

		public static bool ISteamGameServerUGC_SetReturnOnlyIDs(UGCQueryHandle_t handle, bool bReturnOnlyIDs) { return default(bool); }

		public static bool ISteamGameServerUGC_SetReturnKeyValueTags(UGCQueryHandle_t handle, bool bReturnKeyValueTags) { return default(bool); }

		public static bool ISteamGameServerUGC_SetReturnLongDescription(UGCQueryHandle_t handle, bool bReturnLongDescription) { return default(bool); }

		public static bool ISteamGameServerUGC_SetReturnMetadata(UGCQueryHandle_t handle, bool bReturnMetadata) { return default(bool); }

		public static bool ISteamGameServerUGC_SetReturnChildren(UGCQueryHandle_t handle, bool bReturnChildren) { return default(bool); }

		public static bool ISteamGameServerUGC_SetReturnAdditionalPreviews(UGCQueryHandle_t handle, bool bReturnAdditionalPreviews) { return default(bool); }

		public static bool ISteamGameServerUGC_SetReturnTotalOnly(UGCQueryHandle_t handle, bool bReturnTotalOnly) { return default(bool); }

		public static bool ISteamGameServerUGC_SetReturnPlaytimeStats(UGCQueryHandle_t handle, uint unDays) { return default(bool); }

		public static bool ISteamGameServerUGC_SetLanguage(UGCQueryHandle_t handle, InteropHelp.UTF8StringHandle pchLanguage) { return default(bool); }

		public static bool ISteamGameServerUGC_SetAllowCachedResponse(UGCQueryHandle_t handle, uint unMaxAgeSeconds) { return default(bool); }

		public static bool ISteamGameServerUGC_SetCloudFileNameFilter(UGCQueryHandle_t handle, InteropHelp.UTF8StringHandle pMatchCloudFileName) { return default(bool); }

		public static bool ISteamGameServerUGC_SetMatchAnyTag(UGCQueryHandle_t handle, bool bMatchAnyTag) { return default(bool); }

		public static bool ISteamGameServerUGC_SetSearchText(UGCQueryHandle_t handle, InteropHelp.UTF8StringHandle pSearchText) { return default(bool); }

		public static bool ISteamGameServerUGC_SetRankedByTrendDays(UGCQueryHandle_t handle, uint unDays) { return default(bool); }

		public static bool ISteamGameServerUGC_AddRequiredKeyValueTag(UGCQueryHandle_t handle, InteropHelp.UTF8StringHandle pKey, InteropHelp.UTF8StringHandle pValue) { return default(bool); }

		public static ulong ISteamGameServerUGC_RequestUGCDetails(PublishedFileId_t nPublishedFileID, uint unMaxAgeSeconds) { return default(ulong); }

		public static ulong ISteamGameServerUGC_CreateItem(AppId_t nConsumerAppId, EWorkshopFileType eFileType) { return default(ulong); }

		public static ulong ISteamGameServerUGC_StartItemUpdate(AppId_t nConsumerAppId, PublishedFileId_t nPublishedFileID) { return default(ulong); }

		public static bool ISteamGameServerUGC_SetItemTitle(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchTitle) { return default(bool); }

		public static bool ISteamGameServerUGC_SetItemDescription(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchDescription) { return default(bool); }

		public static bool ISteamGameServerUGC_SetItemUpdateLanguage(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchLanguage) { return default(bool); }

		public static bool ISteamGameServerUGC_SetItemMetadata(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchMetaData) { return default(bool); }

		public static bool ISteamGameServerUGC_SetItemVisibility(UGCUpdateHandle_t handle, ERemoteStoragePublishedFileVisibility eVisibility) { return default(bool); }

		public static bool ISteamGameServerUGC_SetItemTags(UGCUpdateHandle_t updateHandle, IntPtr pTags) { return default(bool); }

		public static bool ISteamGameServerUGC_SetItemContent(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pszContentFolder) { return default(bool); }

		public static bool ISteamGameServerUGC_SetItemPreview(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pszPreviewFile) { return default(bool); }

		public static bool ISteamGameServerUGC_RemoveItemKeyValueTags(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchKey) { return default(bool); }

		public static bool ISteamGameServerUGC_AddItemKeyValueTag(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchKey, InteropHelp.UTF8StringHandle pchValue) { return default(bool); }

		public static bool ISteamGameServerUGC_AddItemPreviewFile(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pszPreviewFile, EItemPreviewType type) { return default(bool); }

		public static bool ISteamGameServerUGC_AddItemPreviewVideo(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pszVideoID) { return default(bool); }

		public static bool ISteamGameServerUGC_UpdateItemPreviewFile(UGCUpdateHandle_t handle, uint index, InteropHelp.UTF8StringHandle pszPreviewFile) { return default(bool); }

		public static bool ISteamGameServerUGC_UpdateItemPreviewVideo(UGCUpdateHandle_t handle, uint index, InteropHelp.UTF8StringHandle pszVideoID) { return default(bool); }

		public static bool ISteamGameServerUGC_RemoveItemPreview(UGCUpdateHandle_t handle, uint index) { return default(bool); }

		public static ulong ISteamGameServerUGC_SubmitItemUpdate(UGCUpdateHandle_t handle, InteropHelp.UTF8StringHandle pchChangeNote) { return default(ulong); }

		public static EItemUpdateStatus ISteamGameServerUGC_GetItemUpdateProgress(UGCUpdateHandle_t handle, out ulong punBytesProcessed, out ulong punBytesTotal) { punBytesProcessed = default(ulong); punBytesTotal = default(ulong); return default(EItemUpdateStatus); }

		public static ulong ISteamGameServerUGC_SetUserItemVote(PublishedFileId_t nPublishedFileID, bool bVoteUp) { return default(ulong); }

		public static ulong ISteamGameServerUGC_GetUserItemVote(PublishedFileId_t nPublishedFileID) { return default(ulong); }

		public static ulong ISteamGameServerUGC_AddItemToFavorites(AppId_t nAppId, PublishedFileId_t nPublishedFileID) { return default(ulong); }

		public static ulong ISteamGameServerUGC_RemoveItemFromFavorites(AppId_t nAppId, PublishedFileId_t nPublishedFileID) { return default(ulong); }

		public static ulong ISteamGameServerUGC_SubscribeItem(PublishedFileId_t nPublishedFileID) { return default(ulong); }

		public static ulong ISteamGameServerUGC_UnsubscribeItem(PublishedFileId_t nPublishedFileID) { return default(ulong); }

		public static uint ISteamGameServerUGC_GetNumSubscribedItems() { return default(uint); }

		public static uint ISteamGameServerUGC_GetSubscribedItems(PublishedFileId_t[] pvecPublishedFileID, uint cMaxEntries) { return default(uint); }

		public static uint ISteamGameServerUGC_GetItemState(PublishedFileId_t nPublishedFileID) { return default(uint); }

		public static bool ISteamGameServerUGC_GetItemInstallInfo(PublishedFileId_t nPublishedFileID, out ulong punSizeOnDisk, IntPtr pchFolder, uint cchFolderSize, out uint punTimeStamp) { punSizeOnDisk = default(ulong); punTimeStamp = default(uint); return default(bool); }

		public static bool ISteamGameServerUGC_GetItemDownloadInfo(PublishedFileId_t nPublishedFileID, out ulong punBytesDownloaded, out ulong punBytesTotal) { punBytesDownloaded = default(ulong); punBytesTotal = default(ulong); return default(bool); }

		public static bool ISteamGameServerUGC_DownloadItem(PublishedFileId_t nPublishedFileID, bool bHighPriority) { return default(bool); }

		public static bool ISteamGameServerUGC_BInitWorkshopForGameServer(DepotId_t unWorkshopDepotID, InteropHelp.UTF8StringHandle pszFolder) { return default(bool); }

		public static void ISteamGameServerUGC_SuspendDownloads(bool bSuspend) {}

		public static ulong ISteamGameServerUGC_StartPlaytimeTracking(PublishedFileId_t[] pvecPublishedFileID, uint unNumPublishedFileIDs) { return default(ulong); }

		public static ulong ISteamGameServerUGC_StopPlaytimeTracking(PublishedFileId_t[] pvecPublishedFileID, uint unNumPublishedFileIDs) { return default(ulong); }

		public static ulong ISteamGameServerUGC_StopPlaytimeTrackingForAllItems() { return default(ulong); }

		public static ulong ISteamGameServerUGC_AddDependency(PublishedFileId_t nParentPublishedFileID, PublishedFileId_t nChildPublishedFileID) { return default(ulong); }

		public static ulong ISteamGameServerUGC_RemoveDependency(PublishedFileId_t nParentPublishedFileID, PublishedFileId_t nChildPublishedFileID) { return default(ulong); }

		public static uint ISteamGameServerUtils_GetSecondsSinceAppActive() { return default(uint); }

		public static uint ISteamGameServerUtils_GetSecondsSinceComputerActive() { return default(uint); }

		public static EUniverse ISteamGameServerUtils_GetConnectedUniverse() { return default(EUniverse); }

		public static uint ISteamGameServerUtils_GetServerRealTime() { return default(uint); }

		public static IntPtr ISteamGameServerUtils_GetIPCountry() { return default(IntPtr); }

		public static bool ISteamGameServerUtils_GetImageSize(int iImage, out uint pnWidth, out uint pnHeight) { pnWidth = default(uint); pnHeight = default(uint); return default(bool); }

		public static bool ISteamGameServerUtils_GetImageRGBA(int iImage, byte[] pubDest, int nDestBufferSize) { return default(bool); }

		public static bool ISteamGameServerUtils_GetCSERIPPort(out uint unIP, out ushort usPort) { unIP = default(uint); usPort = default(ushort); return default(bool); }

		public static byte ISteamGameServerUtils_GetCurrentBatteryPower() { return default(byte); }

		public static uint ISteamGameServerUtils_GetAppID() { return default(uint); }

		public static void ISteamGameServerUtils_SetOverlayNotificationPosition(ENotificationPosition eNotificationPosition) {}

		public static bool ISteamGameServerUtils_IsAPICallCompleted(SteamAPICall_t hSteamAPICall, out bool pbFailed) { pbFailed = default(bool); return default(bool); }

		public static ESteamAPICallFailure ISteamGameServerUtils_GetAPICallFailureReason(SteamAPICall_t hSteamAPICall) { return default(ESteamAPICallFailure); }

		public static bool ISteamGameServerUtils_GetAPICallResult(SteamAPICall_t hSteamAPICall, IntPtr pCallback, int cubCallback, int iCallbackExpected, out bool pbFailed) { pbFailed = default(bool); return default(bool); }

		public static uint ISteamGameServerUtils_GetIPCCallCount() { return default(uint); }

		public static void ISteamGameServerUtils_SetWarningMessageHook(SteamAPIWarningMessageHook_t pFunction) {}

		public static bool ISteamGameServerUtils_IsOverlayEnabled() { return default(bool); }

		public static bool ISteamGameServerUtils_BOverlayNeedsPresent() { return default(bool); }

		public static ulong ISteamGameServerUtils_CheckFileSignature(InteropHelp.UTF8StringHandle szFileName) { return default(ulong); }

		public static bool ISteamGameServerUtils_ShowGamepadTextInput(EGamepadTextInputMode eInputMode, EGamepadTextInputLineMode eLineInputMode, InteropHelp.UTF8StringHandle pchDescription, uint unCharMax, InteropHelp.UTF8StringHandle pchExistingText) { return default(bool); }

		public static uint ISteamGameServerUtils_GetEnteredGamepadTextLength() { return default(uint); }

		public static bool ISteamGameServerUtils_GetEnteredGamepadTextInput(IntPtr pchText, uint cchText) { return default(bool); }

		public static IntPtr ISteamGameServerUtils_GetSteamUILanguage() { return default(IntPtr); }

		public static bool ISteamGameServerUtils_IsSteamRunningInVR() { return default(bool); }

		public static void ISteamGameServerUtils_SetOverlayNotificationInset(int nHorizontalInset, int nVerticalInset) {}

		public static bool ISteamGameServerUtils_IsSteamInBigPictureMode() { return default(bool); }

		public static void ISteamGameServerUtils_StartVRDashboard() {}

		public static bool ISteamGameServerUtils_IsVRHeadsetStreamingEnabled() { return default(bool); }

		public static void ISteamGameServerUtils_SetVRHeadsetStreamingEnabled(bool bEnabled) {}
	}
}
