#if USE_UNI_LUA
using LuaAPI = UniLua.Lua;
using RealStatePtr = UniLua.ILuaState;
using LuaCSFunction = UniLua.CSharpFunctionDelegate;
#else
using LuaAPI = XLua.LuaDLL.Lua;
using RealStatePtr = System.IntPtr;
using LuaCSFunction = XLua.LuaDLL.lua_CSFunction;
#endif

using XLua;
using System.Collections.Generic;


namespace XLua.CSObjectWrap
{
    using Utils = XLua.Utils;
    public class ProjectXCoreProjectXAppWrap
    {
        public static void __Register(RealStatePtr L)
        {
			ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			System.Type type = typeof(ProjectX.Core.ProjectXApp);
			Utils.BeginObjectRegister(type, L, translator, 0, 523, 122, 0);

			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginActivityListUpdate", _m_BeginActivityListUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddActivityListItem", _m_AddActivityListItem);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndActivityListUpdate", _m_EndActivityListUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SelectActivity", _m_SelectActivity);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginActivityDailyRechargeUpdate", _m_BeginActivityDailyRechargeUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddActivityReward", _m_AddActivityReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndActivityDailyRechargeUpdate", _m_EndActivityDailyRechargeUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetActivityError", _m_SetActivityError);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetAnswerReminderState", _m_SetAnswerReminderState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetAnswerReminderPending", _m_SetAnswerReminderPending);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginAnswerEntry", _m_BeginAnswerEntry);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowAnswerQuestion", _m_ShowAnswerQuestion);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "RejectAnswerEntry", _m_RejectAnswerEntry);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CompleteAnswerChoice", _m_CompleteAnswerChoice);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ResetAnswerState", _m_ResetAnswerState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowArena", _m_ShowArena);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetArenaState", _m_SetArenaState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetArenaError", _m_SetArenaError);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginBagUpdate", _m_BeginBagUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddBagItem", _m_AddBagItem);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndBagUpdate", _m_EndBagUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginBagHeaderUpdate", _m_BeginBagHeaderUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndBagHeaderUpdate", _m_EndBagHeaderUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "UpsertBagItem", _m_UpsertBagItem);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "RemoveBagItem", _m_RemoveBagItem);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetBagCount", _m_GetBagCount);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetBagQuantity", _m_GetBagQuantity);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetBagItemId", _m_GetBagItemId);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "QueueBagUseReward", _m_QueueBagUseReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowBloodFight", _m_ShowBloodFight);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetBloodFightState", _m_SetBloodFightState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddLocalChatMessage", _m_AddLocalChatMessage);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddChatMessage", _m_AddChatMessage);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddPrivateChatMessage", _m_AddPrivateChatMessage);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetChatError", _m_SetChatError);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddSystemChatMessage", _m_AddSystemChatMessage);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "IsDrawActive", _m_IsDrawActive);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowTask", _m_ShowTask);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowSettings", _m_ShowSettings);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddPlayerExperience", _m_AddPlayerExperience);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetPlayerPower", _m_SetPlayerPower);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetPlayerVipLevel", _m_SetPlayerVipLevel);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetPlayerLevelAndPower", _m_SetPlayerLevelAndPower);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetPlayerPotential", _m_SetPlayerPotential);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetPlayerSoul", _m_SetPlayerSoul);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetCurrency", _m_SetCurrency);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetCurrency", _m_GetCurrency);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetHudOnlineReward", _m_SetHudOnlineReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetHudDiscountState", _m_SetHudDiscountState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetHudRedDot", _m_SetHudRedDot);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SynchronizeServerTime", _m_SynchronizeServerTime);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetServerUnixSeconds", _m_GetServerUnixSeconds);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetServerTodaySeconds", _m_GetServerTodaySeconds);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowLoading", _m_ShowLoading);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "HideLoading", _m_HideLoading);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowToast", _m_ShowToast);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginRewardUpdate", _m_BeginRewardUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddRewardRecord", _m_AddRewardRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndRewardUpdate", _m_EndRewardUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SyncHeroSelection", _m_SyncHeroSelection);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetFormationCombatCount", _m_GetFormationCombatCount);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetFormationHeroAt", _m_GetFormationHeroAt);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindHeroEquipmentClick", _m_BindHeroEquipmentClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginHeroEquipmentUpdate", _m_BeginHeroEquipmentUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginHeroEquipmentRecord", _m_BeginHeroEquipmentRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetPendingHeroEquipmentAffix", _m_SetPendingHeroEquipmentAffix);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddHeroEquipmentCultivation", _m_AddHeroEquipmentCultivation);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndHeroEquipmentRecord", _m_EndHeroEquipmentRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndHeroEquipmentUpdate", _m_EndHeroEquipmentUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "UpsertHeroEquipmentRecord", _m_UpsertHeroEquipmentRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "NotifyHeroEquipmentCultivationSuccess", _m_NotifyHeroEquipmentCultivationSuccess);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginFaBaoUpdate", _m_BeginFaBaoUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginFaBaoRecord", _m_BeginFaBaoRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddFaBaoCultivation", _m_AddFaBaoCultivation);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndFaBaoRecord", _m_EndFaBaoRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndFaBaoUpdate", _m_EndFaBaoUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetEnhanceMasterLevels", _m_SetEnhanceMasterLevels);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "NotifyEnhanceMasterLevel", _m_NotifyEnhanceMasterLevel);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "UpsertFaBaoRecord", _m_UpsertFaBaoRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetHeroEquipmentFormation", _m_SetHeroEquipmentFormation);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetFaBaoFormation", _m_SetFaBaoFormation);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetFirstHeroEquipmentUid", _m_GetFirstHeroEquipmentUid);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetFirstFaBaoUid", _m_GetFirstFaBaoUid);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetHeroEquipmentFormation", _m_GetHeroEquipmentFormation);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetHeroEquipmentStrengthLevel", _m_GetHeroEquipmentStrengthLevel);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetEquipmentStrengthCost", _m_GetEquipmentStrengthCost);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetFaBaoFormation", _m_GetFaBaoFormation);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowHeroEquipment", _m_ShowHeroEquipment);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginTaskUpdate", _m_BeginTaskUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddTaskRecord", _m_AddTaskRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndTaskUpdate", _m_EndTaskUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginTaskClaim", _m_BeginTaskClaim);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "FailTaskClaim", _m_FailTaskClaim);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndTaskRewardUpdate", _m_EndTaskRewardUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "UpsertTaskRecord", _m_UpsertTaskRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "UpsertTaskRecordByDefinition", _m_UpsertTaskRecordByDefinition);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "MarkTaskClaimed", _m_MarkTaskClaimed);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "UpsertTrackedMission", _m_UpsertTrackedMission);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "RemoveTrackedMission", _m_RemoveTrackedMission);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "UpdateTaskHotPoint", _m_UpdateTaskHotPoint);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetStatus", _m_SetStatus);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "Complete", _m_Complete);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "Fail", _m_Fail);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindPlayerHudControls", _m_BindPlayerHudControls);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetEquipmentPart", _m_GetEquipmentPart);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginHeroEquipmentStageChecks", _m_BeginHeroEquipmentStageChecks);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetHeroEquipmentStageOpen", _m_SetHeroEquipmentStageOpen);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ApplyJingJieEnvelope", _m_ApplyJingJieEnvelope);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SendJingJieUpgradeRequest", _m_SendJingJieUpgradeRequest);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowDongFu", _m_ShowDongFu);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetDrawPending", _m_SetDrawPending);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginDrawPoolUpdate", _m_BeginDrawPoolUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddDrawPool", _m_AddDrawPool);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndDrawPoolUpdate", _m_EndDrawPoolUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginDrawResult", _m_BeginDrawResult);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddDrawGuaranteedReward", _m_AddDrawGuaranteedReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddDrawResultReward", _m_AddDrawResultReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndDrawResult", _m_EndDrawResult);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "IsExpectedDrawFailure", _m_IsExpectedDrawFailure);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetDrawError", _m_SetDrawError);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetEquipmentRedDotPending", _m_SetEquipmentRedDotPending);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetEquipmentFragmentPending", _m_SetEquipmentFragmentPending);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowFengShenStory", _m_ShowFengShenStory);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetFengShenStoryState", _m_SetFengShenStoryState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetFengShenStoryChallengeResult", _m_SetFengShenStoryChallengeResult);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetFengShenStoryFightPush", _m_SetFengShenStoryFightPush);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearFengShenStoryRewardPush", _m_ClearFengShenStoryRewardPush);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "PushFengShenStoryReward", _m_PushFengShenStoryReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowFengShenStoryRewardPush", _m_ShowFengShenStoryRewardPush);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowFish", _m_ShowFish);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ConfigureFish", _m_ConfigureFish);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginFishBasket", _m_BeginFishBasket);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddFishBasketSlot", _m_AddFishBasketSlot);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CommitFishBasket", _m_CommitFishBasket);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginFishCycle", _m_BeginFishCycle);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CompleteFishCatch", _m_CompleteFishCatch);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CompleteFishCollect", _m_CompleteFishCollect);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SyncFishTime", _m_SyncFishTime);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CompleteFishStop", _m_CompleteFishStop);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearFishState", _m_ClearFishState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginFishCollect", _m_BeginFishCollect);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "FailFishCollect", _m_FailFishCollect);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ExitFishScene", _m_ExitFishScene);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginFriendListUpdate", _m_BeginFriendListUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginFriendApplicationUpdate", _m_BeginFriendApplicationUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddFriendRecord", _m_AddFriendRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndFriendListUpdate", _m_EndFriendListUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndFriendApplicationUpdate", _m_EndFriendApplicationUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "RemoveFriend", _m_RemoveFriend);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "RemoveFriendApplication", _m_RemoveFriendApplication);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowFunds", _m_ShowFunds);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginFundsPage", _m_BeginFundsPage);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginFundPlan", _m_BeginFundPlan);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginFundTier", _m_BeginFundTier);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddFundReward", _m_AddFundReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndFundTier", _m_EndFundTier);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndFundPlan", _m_EndFundPlan);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CommitFundsPage", _m_CommitFundsPage);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "IsGameplayReminderOpen", _m_IsGameplayReminderOpen);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetYouLiPending", _m_SetYouLiPending);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EnterGameplay", _m_EnterGameplay);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "UpdateGameplayHotPoint", _m_UpdateGameplayHotPoint);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginGuildList", _m_BeginGuildList);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddGuildRecord", _m_AddGuildRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndGuildList", _m_EndGuildList);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetGuildInfo", _m_SetGuildInfo);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginGuildMembers", _m_BeginGuildMembers);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddGuildMember", _m_AddGuildMember);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndGuildMembers", _m_EndGuildMembers);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearGuildState", _m_ClearGuildState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetGuildError", _m_SetGuildError);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowHappyWheel", _m_ShowHappyWheel);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginHappyWheelState", _m_BeginHappyWheelState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddHappyWheelReward", _m_AddHappyWheelReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddHappyWheelHistory", _m_AddHappyWheelHistory);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CommitHappyWheelState", _m_CommitHappyWheelState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginHappyWheelSpin", _m_BeginHappyWheelSpin);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginHappyWheelSpinResult", _m_BeginHappyWheelSpinResult);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddHappyWheelSpinHistory", _m_AddHappyWheelSpinHistory);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddHappyWheelSpinIndex", _m_AddHappyWheelSpinIndex);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CommitHappyWheelSpinResult", _m_CommitHappyWheelSpinResult);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "FailHappyWheelSpin", _m_FailHappyWheelSpin);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearHappyWheelState", _m_ClearHappyWheelState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ApplyHeroBuildSelection", _m_ApplyHeroBuildSelection);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearHeroBuildSelections", _m_ClearHeroBuildSelections);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginHeroUpdate", _m_BeginHeroUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddHeroRecord", _m_AddHeroRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetHeroPower", _m_GetHeroPower);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetHeroAttack", _m_GetHeroAttack);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetHeroHealth", _m_GetHeroHealth);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetPlayerPower", _m_GetPlayerPower);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndHeroUpdate", _m_EndHeroUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginHeroRebirthResponse", _m_BeginHeroRebirthResponse);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddHeroRebirthReward", _m_AddHeroRebirthReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndHeroRebirthResponse", _m_EndHeroRebirthResponse);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginHeroBookSnapshot", _m_BeginHeroBookSnapshot);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddHeroBookEntry", _m_AddHeroBookEntry);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddHeroBookAttribute", _m_AddHeroBookAttribute);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndHeroBookSnapshot", _m_EndHeroBookSnapshot);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginHeroBookUpgrade", _m_BeginHeroBookUpgrade);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddHeroBookUpgradeAttribute", _m_AddHeroBookUpgradeAttribute);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndHeroBookUpgrade", _m_EndHeroBookUpgrade);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginFormationUpdate", _m_BeginFormationUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddFormationRecord", _m_AddFormationRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddFormationDisplayHero", _m_AddFormationDisplayHero);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddFormationCombatHero", _m_AddFormationCombatHero);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndFormationUpdate", _m_EndFormationUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "IsHeroBookUnlocked", _m_IsHeroBookUnlocked);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CanUpgradeHeroBook", _m_CanUpgradeHeroBook);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetHeroBookPending", _m_SetHeroBookPending);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetFormationUpgradePending", _m_SetFormationUpgradePending);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetHeroComposePending", _m_SetHeroComposePending);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "TrackTargetWin", _m_TrackTargetWin);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "TrackTargetDefeat", _m_TrackTargetDefeat);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowJingJie", _m_ShowJingJie);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ApplyJingJieCurrent", _m_ApplyJingJieCurrent);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginJingJieUpgrade", _m_BeginJingJieUpgrade);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CompleteJingJieUpgrade", _m_CompleteJingJieUpgrade);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "FailJingJieUpgrade", _m_FailJingJieUpgrade);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearJingJieState", _m_ClearJingJieState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowKunLun", _m_ShowKunLun);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginKunLunState", _m_BeginKunLunState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddKunLunEnemy", _m_AddKunLunEnemy);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CommitKunLunState", _m_CommitKunLunState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ReturnToLogin", _m_ReturnToLogin);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "InitializePlayer", _m_InitializePlayer);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowLoginUi", _m_ShowLoginUi);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindLoginClick", _m_BindLoginClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowRoleCreateUi", _m_ShowRoleCreateUi);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindRoleCreateClick", _m_BindRoleCreateClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ApplyRoleNameCandidates", _m_ApplyRoleNameCandidates);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowLoginError", _m_ShowLoginError);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginMailUpdate", _m_BeginMailUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginMailRecord", _m_BeginMailRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddMailAttachment", _m_AddMailAttachment);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndMailRecord", _m_EndMailRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndMailUpdate", _m_EndMailUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SelectMail", _m_SelectMail);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "IsMailRead", _m_IsMailRead);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetMailAttachmentCount", _m_GetMailAttachmentCount);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "HasMail", _m_HasMail);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "MoveMailToHistory", _m_MoveMailToHistory);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "DeleteLocalMail", _m_DeleteLocalMail);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "DeleteAllLocalMails", _m_DeleteAllLocalMails);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowMainUi", _m_ShowMainUi);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindBagClick", _m_BindBagClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindSettingsClick", _m_BindSettingsClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindTaskClick", _m_BindTaskClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindHeroClick", _m_BindHeroClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindMailClick", _m_BindMailClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowMail", _m_ShowMail);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindWelfareClick", _m_BindWelfareClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindActivityClick", _m_BindActivityClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindDrawClick", _m_BindDrawClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindGameplayClick", _m_BindGameplayClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowFriend", _m_ShowFriend);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowChat", _m_ShowChat);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowTeam", _m_ShowTeam);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowGuild", _m_ShowGuild);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowWorld", _m_ShowWorld);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowWelfare", _m_ShowWelfare);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowActivity", _m_ShowActivity);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowDraw", _m_ShowDraw);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowGameplay", _m_ShowGameplay);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindShopClick", _m_BindShopClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowShop", _m_ShowShop);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindFriendClick", _m_BindFriendClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindChatClick", _m_BindChatClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindTeamClick", _m_BindTeamClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindGuildClick", _m_BindGuildClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BindWorldClick", _m_BindWorldClick);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowMoneyTree", _m_ShowMoneyTree);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginMoneyTreeState", _m_BeginMoneyTreeState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddMoneyTreeRecord", _m_AddMoneyTreeRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CommitMoneyTreeState", _m_CommitMoneyTreeState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginMoneyTreeShake", _m_BeginMoneyTreeShake);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CompleteMoneyTreeShake", _m_CompleteMoneyTreeShake);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "FailMoneyTreeShake", _m_FailMoneyTreeShake);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearMoneyTreeState", _m_ClearMoneyTreeState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetMonopolyReminderState", _m_SetMonopolyReminderState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetMonopolyReminderPending", _m_SetMonopolyReminderPending);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowMonopoly", _m_ShowMonopoly);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "RejectMonopolyEntry", _m_RejectMonopolyEntry);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginMonopolyBoard", _m_BeginMonopolyBoard);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddMonopolyCell", _m_AddMonopolyCell);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CommitMonopolyBoard", _m_CommitMonopolyBoard);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CompleteMonopolyRoll", _m_CompleteMonopolyRoll);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ResolveMonopolyEvent", _m_ResolveMonopolyEvent);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginMonopolyFinishRewards", _m_BeginMonopolyFinishRewards);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddMonopolyFinishReward", _m_AddMonopolyFinishReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CompleteMonopolyFinish", _m_CompleteMonopolyFinish);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "UpdateMonopolyRewards", _m_UpdateMonopolyRewards);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CompleteMonopolyBuy", _m_CompleteMonopolyBuy);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CompleteMonopolyBattle", _m_CompleteMonopolyBattle);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CompleteMonopolyHand", _m_CompleteMonopolyHand);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "FailMonopolyOperation", _m_FailMonopolyOperation);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowMonopolyGuard", _m_ShowMonopolyGuard);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearMonopolyState", _m_ClearMonopolyState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowMonopolyBuy", _m_ShowMonopolyBuy);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CloseMonopolyFromServer", _m_CloseMonopolyFromServer);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "HandleBack", _m_HandleBack);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "Reconnect", _m_Reconnect);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "Send", _m_Send);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SendUntracked", _m_SendUntracked);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginGameNotice", _m_BeginGameNotice);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddGameNotice", _m_AddGameNotice);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowGameNotice", _m_ShowGameNotice);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CloseGameNotice", _m_CloseGameNotice);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "InvokeGameNoticeClose", _m_InvokeGameNoticeClose);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowResourceRecovery", _m_ShowResourceRecovery);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginResourceRecoveryState", _m_BeginResourceRecoveryState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginResourceRecoveryRecord", _m_BeginResourceRecoveryRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddResourceRecoveryReward", _m_AddResourceRecoveryReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndResourceRecoveryRecord", _m_EndResourceRecoveryRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CommitResourceRecoveryState", _m_CommitResourceRecoveryState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "NotifyPlayerLevelUp", _m_NotifyPlayerLevelUp);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "IsAutomation", _m_IsAutomation);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "HasCommandLineFlag", _m_HasCommandLineFlag);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetLocalUserId", _m_GetLocalUserId);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetRoleName", _m_GetRoleName);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetRoleSex", _m_GetRoleSex);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetPlayerRoleId", _m_GetPlayerRoleId);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowSevenDay", _m_ShowSevenDay);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginSevenDayState", _m_BeginSevenDayState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddSevenDayTask", _m_AddSevenDayTask);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CommitSevenDayState", _m_CommitSevenDayState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginSevenDayClaim", _m_BeginSevenDayClaim);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CompleteSevenDayClaim", _m_CompleteSevenDayClaim);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearSevenDayState", _m_ClearSevenDayState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetShopDisplayItemId", _m_GetShopDisplayItemId);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginShopUpdate", _m_BeginShopUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddShopRecord", _m_AddShopRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndShopUpdate", _m_EndShopUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "IsSoulShopReminderOpen", _m_IsSoulShopReminderOpen);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetGameplayShopPending", _m_SetGameplayShopPending);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowGameplayShop", _m_ShowGameplayShop);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginGameplayShopUpdate", _m_BeginGameplayShopUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddGameplayShopRecord", _m_AddGameplayShopRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndGameplayShopUpdate", _m_EndGameplayShopUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ApplyGameplayShopPurchase", _m_ApplyGameplayShopPurchase);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetGameplayShopBuyCount", _m_SetGameplayShopBuyCount);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearGameplayShopState", _m_ClearGameplayShopState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowGameplayShopPurchaseReward", _m_ShowGameplayShopPurchaseReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowGameplayShopItemDetail", _m_ShowGameplayShopItemDetail);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ApplyShopPurchase", _m_ApplyShopPurchase);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetShopBuyCount", _m_SetShopBuyCount);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearShopState", _m_ClearShopState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "RequestShopCount", _m_RequestShopCount);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowShopPurchaseReward", _m_ShowShopPurchaseReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "IsSpiritActive", _m_IsSpiritActive);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowStaminaClaim", _m_ShowStaminaClaim);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginStaminaClaimState", _m_BeginStaminaClaimState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddStaminaClaimState", _m_AddStaminaClaimState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CommitStaminaClaimState", _m_CommitStaminaClaimState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginStaminaClaimRequest", _m_BeginStaminaClaimRequest);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CompleteStaminaClaimRequest", _m_CompleteStaminaClaimRequest);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetTeamPeerRoleId", _m_GetTeamPeerRoleId);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetTeamLeaderId", _m_GetTeamLeaderId);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetTeamPlayerCount", _m_GetTeamPlayerCount);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "TeamContainsPlayer", _m_TeamContainsPlayer);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginTeamUpdate", _m_BeginTeamUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddTeamPlayerMember", _m_AddTeamPlayerMember);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddTeamPetMember", _m_AddTeamPetMember);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndTeamUpdate", _m_EndTeamUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "MarkTeamCreated", _m_MarkTeamCreated);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ClearTeamState", _m_ClearTeamState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddTeamInvitation", _m_AddTeamInvitation);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "RemoveTeamInvitation", _m_RemoveTeamInvitation);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetTeamError", _m_SetTeamError);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginWelfareSignUpdate", _m_BeginWelfareSignUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddWelfareSign", _m_AddWelfareSign);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndWelfareSignUpdate", _m_EndWelfareSignUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginWelfareOnlineUpdate", _m_BeginWelfareOnlineUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddWelfareOnline", _m_AddWelfareOnline);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndWelfareOnlineUpdate", _m_EndWelfareOnlineUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetWelfareError", _m_SetWelfareError);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CaptureWelfareAndClaim", _m_CaptureWelfareAndClaim);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginWorldChapterList", _m_BeginWorldChapterList);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddWorldChapter", _m_AddWorldChapter);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetWorldChapterProgress", _m_SetWorldChapterProgress);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndWorldChapterList", _m_EndWorldChapterList);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetFirstWorldChapterId", _m_GetFirstWorldChapterId);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetWorldSelectedChapterId", _m_GetWorldSelectedChapterId);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetWorldPreferredStageId", _m_GetWorldPreferredStageId);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetWorldSelectedStageId", _m_GetWorldSelectedStageId);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginWorldStageList", _m_BeginWorldStageList);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginWorldStage", _m_BeginWorldStage);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddWorldStageReward", _m_AddWorldStageReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndWorldStage", _m_EndWorldStage);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetWorldBossReward", _m_SetWorldBossReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddWorldStarBox", _m_AddWorldStarBox);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndWorldStageList", _m_EndWorldStageList);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetWorldStageStatus", _m_SetWorldStageStatus);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ApplyWorldBattleResult", _m_ApplyWorldBattleResult);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ApplyWorldChainLose", _m_ApplyWorldChainLose);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetWorldChainAuto", _m_SetWorldChainAuto);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetWorldChainAutoNext", _m_SetWorldChainAutoNext);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ContinueWorldChain", _m_ContinueWorldChain);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "CancelWorldChain", _m_CancelWorldChain);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowWorldBattleResult", _m_ShowWorldBattleResult);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ApplyWorldBoxClaim", _m_ApplyWorldBoxClaim);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetWorldError", _m_SetWorldError);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetWorldAchievementPending", _m_SetWorldAchievementPending);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetWorldBoxPending", _m_SetWorldBoxPending);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetWorldBoxSnapshotChapterIds", _m_GetWorldBoxSnapshotChapterIds);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowFengShenStoryBattleResult", _m_ShowFengShenStoryBattleResult);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "StopExpedition", _m_StopExpedition);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "GetWorldBoxChapterId", _m_GetWorldBoxChapterId);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "DescribeWorldReward", _m_DescribeWorldReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddWorldRewardRecord", _m_AddWorldRewardRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetWorldAchievementState", _m_SetWorldAchievementState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ApplyWorldAchievementClaim", _m_ApplyWorldAchievementClaim);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowXunBao", _m_ShowXunBao);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetXunBaoState", _m_SetXunBaoState);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginXunBaoOperation", _m_BeginXunBaoOperation);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetXunBaoOperationResult", _m_SetXunBaoOperationResult);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "PlayXunBaoComposeFeedback", _m_PlayXunBaoComposeFeedback);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginXunBaoRewardUpdate", _m_BeginXunBaoRewardUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginXunBaoRewardBatch", _m_BeginXunBaoRewardBatch);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddXunBaoReward", _m_AddXunBaoReward);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndXunBaoRewardBatch", _m_EndXunBaoRewardBatch);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndXunBaoRewardUpdate", _m_EndXunBaoRewardUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "OpenXunBaoSearchTokenBag", _m_OpenXunBaoSearchTokenBag);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "ShowYouLi", _m_ShowYouLi);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "BeginYouLiUpdate", _m_BeginYouLiUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "AddYouLiRecord", _m_AddYouLiRecord);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "EndYouLiUpdate", _m_EndYouLiUpdate);
			Utils.RegisterFunc(L, Utils.METHOD_IDX, "SetYouLiError", _m_SetYouLiError);


			Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsBagInputOpen", _g_get_IsBagInputOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsBagGiftOpen", _g_get_IsBagGiftOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsBagSourceOpen", _g_get_IsBagSourceOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsBagEquipmentInfoOpen", _g_get_IsBagEquipmentInfoOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "BagModalQuantity", _g_get_BagModalQuantity);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "BagModalDisplayText", _g_get_BagModalDisplayText);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "BagChoiceCount", _g_get_BagChoiceCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "BagHasChoice", _g_get_BagHasChoice);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "Status", _g_get_Status);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "CompletionStatus", _g_get_CompletionStatus);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "NetworkState", _g_get_NetworkState);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsBagOpen", _g_get_IsBagOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "BagMissingIconCount", _g_get_BagMissingIconCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsSettingsOpen", _g_get_IsSettingsOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsSettingsDataReady", _g_get_IsSettingsDataReady);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsLoginVisible", _g_get_IsLoginVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "LoginPlayingAnimationCount", _g_get_LoginPlayingAnimationCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsRoleCreateVisible", _g_get_IsRoleCreateVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsGameNoticeOpen", _g_get_IsGameNoticeOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "GameNoticeCount", _g_get_GameNoticeCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "GameNoticeRequested", _g_get_GameNoticeRequested);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsTaskOpen", _g_get_IsTaskOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsGuildOpen", _g_get_IsGuildOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsWorldOpen", _g_get_IsWorldOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsWelfareOpen", _g_get_IsWelfareOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "WorldChapterCount", _g_get_WorldChapterCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "WorldStageCount", _g_get_WorldStageCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "WelfareSignCount", _g_get_WelfareSignCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "WelfareOnlineCount", _g_get_WelfareOnlineCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "WelfareMissingIconCount", _g_get_WelfareMissingIconCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsWelfareHotPointVisible", _g_get_IsWelfareHotPointVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsActivityOpen", _g_get_IsActivityOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "ActivityCount", _g_get_ActivityCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "ActivityRewardCount", _g_get_ActivityRewardCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsActivityEmptyVisible", _g_get_IsActivityEmptyVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsActivityDailyRechargeVisible", _g_get_IsActivityDailyRechargeVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsActivityHotPointVisible", _g_get_IsActivityHotPointVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsDrawOpen", _g_get_IsDrawOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "DrawPoolCount", _g_get_DrawPoolCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "DrawResultCount", _g_get_DrawResultCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsDrawResultVisible", _g_get_IsDrawResultVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsDrawEffectLoaded", _g_get_IsDrawEffectLoaded);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsGameplayOpen", _g_get_IsGameplayOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "GameplayRenderedCount", _g_get_GameplayRenderedCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "GameplayMissingIconCount", _g_get_GameplayMissingIconCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsGameplayEmptyVisible", _g_get_IsGameplayEmptyVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "GameplayEnterButtonCount", _g_get_GameplayEnterButtonCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsYouLiOpen", _g_get_IsYouLiOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "YouLiRenderedCount", _g_get_YouLiRenderedCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsYouLiEmptyVisible", _g_get_IsYouLiEmptyVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsFengShenStoryOpen", _g_get_IsFengShenStoryOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsFengShenStoryAuthoritativeVisible", _g_get_IsFengShenStoryAuthoritativeVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsArenaOpen", _g_get_IsArenaOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsArenaAuthoritativeVisible", _g_get_IsArenaAuthoritativeVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsKunLunOpen", _g_get_IsKunLunOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsKunLunAuthoritativeVisible", _g_get_IsKunLunAuthoritativeVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsBloodFightOpen", _g_get_IsBloodFightOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsBloodFightAuthoritativeVisible", _g_get_IsBloodFightAuthoritativeVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsXunBaoOpen", _g_get_IsXunBaoOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsXunBaoAuthoritativeVisible", _g_get_IsXunBaoAuthoritativeVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsSevenDayOpen", _g_get_IsSevenDayOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsSevenDayAuthoritativeVisible", _g_get_IsSevenDayAuthoritativeVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsStaminaClaimOpen", _g_get_IsStaminaClaimOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsStaminaClaimAuthoritativeVisible", _g_get_IsStaminaClaimAuthoritativeVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsResourceRecoveryOpen", _g_get_IsResourceRecoveryOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsResourceRecoveryAuthoritativeVisible", _g_get_IsResourceRecoveryAuthoritativeVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsFundsOpen", _g_get_IsFundsOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsFundsAuthoritativeVisible", _g_get_IsFundsAuthoritativeVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsGameplayShopOpen", _g_get_IsGameplayShopOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "GameplayShopRenderedCount", _g_get_GameplayShopRenderedCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "GameplayShopMissingIconCount", _g_get_GameplayShopMissingIconCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "TaskCount", _g_get_TaskCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsTaskHotPointVisible", _g_get_IsTaskHotPointVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsRewardVisible", _g_get_IsRewardVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "RewardCount", _g_get_RewardCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsHeroOpen", _g_get_IsHeroOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsHeroEquipmentOpen", _g_get_IsHeroEquipmentOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "HeroEquipmentCount", _g_get_HeroEquipmentCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "FaBaoCount", _g_get_FaBaoCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "HeroEquipmentMissingIconCount", _g_get_HeroEquipmentMissingIconCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "HeroCount", _g_get_HeroCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsErrorVisible", _g_get_IsErrorVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsLoadingVisible", _g_get_IsLoadingVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsToastVisible", _g_get_IsToastVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsServerTimeSynchronized", _g_get_IsServerTimeSynchronized);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsMailOpen", _g_get_IsMailOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "MailCount", _g_get_MailCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "MailMissingIconCount", _g_get_MailMissingIconCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsMailRedDotVisible", _g_get_IsMailRedDotVisible);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsShopOpen", _g_get_IsShopOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "ShopCount", _g_get_ShopCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "ShopMissingIconCount", _g_get_ShopMissingIconCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsFriendOpen", _g_get_IsFriendOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "FriendCount", _g_get_FriendCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "FriendApplicationCount", _g_get_FriendApplicationCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "FriendRenderedCount", _g_get_FriendRenderedCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsChatOpen", _g_get_IsChatOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "ChatCount", _g_get_ChatCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "ChatRenderedCount", _g_get_ChatRenderedCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsTeamOpen", _g_get_IsTeamOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "TeamPlayerCount", _g_get_TeamPlayerCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "TeamRenderedPlayerCount", _g_get_TeamRenderedPlayerCount);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "CurrentAppState", _g_get_CurrentAppState);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "HeroEquipmentStageChecksReady", _g_get_HeroEquipmentStageChecksReady);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsDongFuOpen", _g_get_IsDongFuOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsFishOpen", _g_get_IsFishOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsGardenOpen", _g_get_IsGardenOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsJingJieOpen", _g_get_IsJingJieOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsJingJiePreviewOpen", _g_get_IsJingJiePreviewOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsJingJieBagSurfaceActive", _g_get_IsJingJieBagSurfaceActive);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "JingJieCurrentId", _g_get_JingJieCurrentId);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsLibraryOpen", _g_get_IsLibraryOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsFormationPopupOpen", _g_get_IsFormationPopupOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsSpiritOpen", _g_get_IsSpiritOpen);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "CurrentStoryStep", _g_get_CurrentStoryStep);
            Utils.RegisterFunc(L, Utils.GETTER_IDX, "IsStoryDialogueOpen", _g_get_IsStoryDialogueOpen);


			Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteActivityValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteArenaValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "SelectBagItem", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "InvokeBagControl", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "ValidateBagStatic", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteBagG3Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "BeginBagG4Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "ContinueBagG4AfterBatchUse", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RunBagG4DirectUse", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "BeginBagReloadValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "BeginBagDisconnectValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteBagG4Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteBloodFightValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteChatValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "GetValidatedControlIds", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "PrepareSettingsVisualState", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RestoreSettingsVisualPreferences", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "ValidateFoundation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "BeginPlayerHudValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "ValidateRewardPresentation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteHeroReadValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteHeroLuaReadValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteFormationMutationValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteFormationLuaMutationValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RunHeroG4ControlValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "ContinueHeroG4FormationRestore", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RunHeroLockedControlValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteHeroG4Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteFormationInvalidValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteHeroEquipmentReadValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteHeroEquipmentMutationValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteHeroEquipmentMaterialValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RunHeroEquipmentG4Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RunHeroEquipmentG5VisualValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteTaskMutationValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RunTaskG4Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RunHeroCultivationG3Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteHeroCultivationG3Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RunHeroCultivationG4Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RunEnhanceMasterG3Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RunHeroRebirthG3Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RunHeroRebirthG4Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "BeginDrawClosureBagRefresh", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteDrawClosureBagRefresh", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteDrawClosureHeroLevelUp", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteDrawClosureFormation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteDrawClosureModuleReentry", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteDrawClosureReconnect", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteDrawClosureAccountIsolation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "BeginFengShenStoryValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteFengShenStoryValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "BeginBattleFengShenStoryValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CaptureFriendAndDeleteValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteFriendMutationValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteFundsValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteGameplayValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RunGameplayValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "MakeGuildValidationName", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CaptureGuildAndLeaveValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteGuildValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteKunLunValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "ValidateLoginUi", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "ValidateRoleCreateUi", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteLoginValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteMailClaimValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "BeginMailG4Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteMailRepeatValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteMailClaimAllValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteMailReadAllValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteResourceRecoveryValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteSevenDayValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteGameplayShopsValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteGameplayShopsVisualValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "BeginGameplayShopsG4Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "RecordGameplayShopG4Event", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "ValidateGameplayShopPurchase", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "ValidateGameplayShopRefresh", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "BeginShopG4Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "BeginShopG3Validation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteShopRefreshFailureValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteShopCountValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteShopFailureValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "PrepareShopPurchaseValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteShopPurchaseValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteStaminaClaimValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CaptureTeamAndLeaveValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteTeamValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteWelfareValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CaptureWorldMapAndContinue", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CaptureWorldBattleAndRefresh", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteWorldBattleValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteWorldAccountIsolationValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteXunBaoValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "CompleteYouLiValidation", type, LazyMemberTypes.Method, false);
            Utils.RegisterLazyFunc(L, Utils.GETTER_IDX, "IsSnapshotContextReady", type, LazyMemberTypes.PropertyGet, false);
            Utils.RegisterLazyFunc(L, Utils.GETTER_IDX, "AppStateName", type, LazyMemberTypes.PropertyGet, false);
            Utils.RegisterLazyFunc(L, Utils.GETTER_IDX, "LocalUserId", type, LazyMemberTypes.PropertyGet, false);
            Utils.RegisterLazyFunc(L, Utils.GETTER_IDX, "PlayerRoleId", type, LazyMemberTypes.PropertyGet, false);
            Utils.RegisterLazyFunc(L, Utils.GETTER_IDX, "PlayerName", type, LazyMemberTypes.PropertyGet, false);
            Utils.RegisterLazyFunc(L, Utils.GETTER_IDX, "IsNetworkDisconnectedOrFaulted", type, LazyMemberTypes.PropertyGet, false);
            Utils.RegisterLazyFunc(L, Utils.METHOD_IDX, "PacketObserved", type, LazyMemberTypes.Event, false);

			Utils.EndObjectRegister(type, L, translator, null, null,
			    null, null, null);

		    Utils.BeginClassRegister(type, L, __CreateInstance, 29, 1, 0);


            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "LoginButtonPath", ProjectX.Core.ProjectXApp.LoginButtonPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "LoginServerButtonPath", ProjectX.Core.ProjectXApp.LoginServerButtonPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "BagPath", ProjectX.Core.ProjectXApp.BagPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "SettingsPath", ProjectX.Core.ProjectXApp.SettingsPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "TaskPath", ProjectX.Core.ProjectXApp.TaskPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "FormationPath", ProjectX.Core.ProjectXApp.FormationPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "HeroBagPath", ProjectX.Core.ProjectXApp.HeroBagPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "HeroRecyclePath", ProjectX.Core.ProjectXApp.HeroRecyclePath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "MailPath", ProjectX.Core.ProjectXApp.MailPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "ShopPath", ProjectX.Core.ProjectXApp.ShopPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "ShopSubmenuPath", ProjectX.Core.ProjectXApp.ShopSubmenuPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "ShopCoinShortcutPath", ProjectX.Core.ProjectXApp.ShopCoinShortcutPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "FriendPath", ProjectX.Core.ProjectXApp.FriendPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "ChatPath", ProjectX.Core.ProjectXApp.ChatPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "TeamLegacyPath", ProjectX.Core.ProjectXApp.TeamLegacyPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "GuildPath", ProjectX.Core.ProjectXApp.GuildPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "WorldPath", ProjectX.Core.ProjectXApp.WorldPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "WelfareLegacyPath", ProjectX.Core.ProjectXApp.WelfareLegacyPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "ActivityPath", ProjectX.Core.ProjectXApp.ActivityPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "RankingPath", ProjectX.Core.ProjectXApp.RankingPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "DrawPath", ProjectX.Core.ProjectXApp.DrawPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "GameplayPath", ProjectX.Core.ProjectXApp.GameplayPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "MainCharacterPath", ProjectX.Core.ProjectXApp.MainCharacterPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "EquipmentMenuPath", ProjectX.Core.ProjectXApp.EquipmentMenuPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "EquipmentBagPath", ProjectX.Core.ProjectXApp.EquipmentBagPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "FaBaoBagPath", ProjectX.Core.ProjectXApp.FaBaoBagPath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "JingJiePath", ProjectX.Core.ProjectXApp.JingJiePath);
            Utils.RegisterObject(L, translator, Utils.CLS_IDX, "JingJieHeadPath", ProjectX.Core.ProjectXApp.JingJieHeadPath);

			Utils.RegisterFunc(L, Utils.CLS_GETTER_IDX, "Instance", _g_get_Instance);



			Utils.EndClassRegister(type, L, translator);
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int __CreateInstance(RealStatePtr L)
        {

			try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
				if(LuaAPI.lua_gettop(L) == 1)
				{

					var gen_ret = new ProjectX.Core.ProjectXApp();
					translator.Push(L, gen_ret);

					return 1;
				}

			}
			catch(System.Exception gen_e) {
				return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
			}
            return LuaAPI.luaL_error(L, "invalid arguments to ProjectX.Core.ProjectXApp constructor!");

        }








        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginActivityListUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.BeginActivityListUpdate( _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddActivityListItem(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _rawTag = LuaAPI.lua_tonumber(L, 2);
                    string _name = LuaAPI.lua_tostring(L, 3);
                    bool _hotPoint = LuaAPI.lua_toboolean(L, 4);
                    bool _isNew = LuaAPI.lua_toboolean(L, 5);
                    double _rawRemainingSeconds = LuaAPI.lua_tonumber(L, 6);

                    gen_to_be_invoked.AddActivityListItem( _rawTag, _name, _hotPoint, _isNew, _rawRemainingSeconds );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndActivityListUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndActivityListUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SelectActivity(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _rawTag = LuaAPI.lua_tonumber(L, 2);

                    gen_to_be_invoked.SelectActivity( _rawTag );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginActivityDailyRechargeUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _weChatVisible = LuaAPI.lua_toboolean(L, 2);
                    bool _recharged = LuaAPI.lua_toboolean(L, 3);
                    bool _claimed = LuaAPI.lua_toboolean(L, 4);
                    bool _weChatRecharged = LuaAPI.lua_toboolean(L, 5);
                    bool _weChatClaimed = LuaAPI.lua_toboolean(L, 6);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 7);

                    gen_to_be_invoked.BeginActivityDailyRechargeUpdate( _weChatVisible, _recharged, _claimed, _weChatRecharged, _weChatClaimed, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddActivityReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _rewardType = LuaAPI.xlua_tointeger(L, 2);
                    double _rawAmount = LuaAPI.lua_tonumber(L, 3);
                    string _name = LuaAPI.lua_tostring(L, 4);
                    int _picture = LuaAPI.xlua_tointeger(L, 5);
                    int _quality = LuaAPI.xlua_tointeger(L, 6);

                    gen_to_be_invoked.AddActivityReward( _rewardType, _rawAmount, _name, _picture, _quality );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndActivityDailyRechargeUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _validation = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.EndActivityDailyRechargeUpdate( _validation );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetActivityError(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _message = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.SetActivityError( _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetAnswerReminderState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _rounds = LuaAPI.lua_tonumber(L, 2);
                    bool _questionActive = LuaAPI.lua_toboolean(L, 3);

                    gen_to_be_invoked.SetAnswerReminderState( _rounds, _questionActive );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetAnswerReminderPending(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _pending = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.SetAnswerReminderPending( _pending );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginAnswerEntry(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BeginAnswerEntry(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowAnswerQuestion(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _questionIndex = LuaAPI.xlua_tointeger(L, 2);
                    int _remaining = LuaAPI.xlua_tointeger(L, 3);
                    string _question = LuaAPI.lua_tostring(L, 4);
                    string _answer1 = LuaAPI.lua_tostring(L, 5);
                    string _answer2 = LuaAPI.lua_tostring(L, 6);
                    string _answer3 = LuaAPI.lua_tostring(L, 7);
                    string _answer4 = LuaAPI.lua_tostring(L, 8);

                    gen_to_be_invoked.ShowAnswerQuestion( _questionIndex, _remaining, _question, _answer1, _answer2, _answer3, _answer4 );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_RejectAnswerEntry(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _tip = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.RejectAnswerEntry( _tip );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CompleteAnswerChoice(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _correct = LuaAPI.lua_toboolean(L, 2);
                    int _correctIndex = LuaAPI.xlua_tointeger(L, 3);
                    double _currentReward = LuaAPI.lua_tonumber(L, 4);
                    double _finalGold = LuaAPI.lua_tonumber(L, 5);

                    gen_to_be_invoked.CompleteAnswerChoice( _correct, _correctIndex, _currentReward, _finalGold );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ResetAnswerState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ResetAnswerState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowArena(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowArena(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetArenaState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _opponents = LuaAPI.xlua_tointeger(L, 2);
                    double _rank = LuaAPI.lua_tonumber(L, 3);
                    int _remaining = LuaAPI.xlua_tointeger(L, 4);
                    int _challenged = LuaAPI.xlua_tointeger(L, 5);
                    int _bought = LuaAPI.xlua_tointeger(L, 6);
                    double _score = LuaAPI.lua_tonumber(L, 7);

                    gen_to_be_invoked.SetArenaState( _opponents, _rank, _remaining, _challenged, _bought, _score );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetArenaError(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _message = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.SetArenaError( _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginBagUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.BeginBagUpdate( _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddBagItem(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _slot = LuaAPI.xlua_tointeger(L, 2);
                    int _itemId = LuaAPI.xlua_tointeger(L, 3);
                    int _quantity = LuaAPI.xlua_tointeger(L, 4);
                    string _itemName = LuaAPI.lua_tostring(L, 5);
                    string _description = LuaAPI.lua_tostring(L, 6);
                    int _picture = LuaAPI.xlua_tointeger(L, 7);
                    int _quality = LuaAPI.xlua_tointeger(L, 8);
                    int _useType = LuaAPI.xlua_tointeger(L, 9);
                    int _useJump = LuaAPI.xlua_tointeger(L, 10);
                    int _sortPriority = LuaAPI.xlua_tointeger(L, 11);
                    int _itemType = LuaAPI.xlua_tointeger(L, 12);
                    string _itemFrom = LuaAPI.lua_tostring(L, 13);
                    string _choices = LuaAPI.lua_tostring(L, 14);
                    string _sources = LuaAPI.lua_tostring(L, 15);

                    gen_to_be_invoked.AddBagItem( _slot, _itemId, _quantity, _itemName, _description, _picture, _quality, _useType, _useJump, _sortPriority, _itemType, _itemFrom, _choices, _sources );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndBagUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndBagUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginBagHeaderUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.BeginBagHeaderUpdate( _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndBagHeaderUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndBagHeaderUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_UpsertBagItem(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _slot = LuaAPI.xlua_tointeger(L, 2);
                    int _itemId = LuaAPI.xlua_tointeger(L, 3);
                    int _quantity = LuaAPI.xlua_tointeger(L, 4);
                    string _itemName = LuaAPI.lua_tostring(L, 5);
                    string _description = LuaAPI.lua_tostring(L, 6);
                    int _picture = LuaAPI.xlua_tointeger(L, 7);
                    int _quality = LuaAPI.xlua_tointeger(L, 8);
                    int _useType = LuaAPI.xlua_tointeger(L, 9);
                    int _useJump = LuaAPI.xlua_tointeger(L, 10);
                    int _sortPriority = LuaAPI.xlua_tointeger(L, 11);
                    int _itemType = LuaAPI.xlua_tointeger(L, 12);
                    string _itemFrom = LuaAPI.lua_tostring(L, 13);
                    string _choices = LuaAPI.lua_tostring(L, 14);
                    string _sources = LuaAPI.lua_tostring(L, 15);

                    gen_to_be_invoked.UpsertBagItem( _slot, _itemId, _quantity, _itemName, _description, _picture, _quality, _useType, _useJump, _sortPriority, _itemType, _itemFrom, _choices, _sources );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_RemoveBagItem(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _slot = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.RemoveBagItem( _slot );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetBagCount(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetBagCount(  );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetBagQuantity(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _slot = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.GetBagQuantity( _slot );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetBagItemId(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _slot = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.GetBagItemId( _slot );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_QueueBagUseReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _itemId = LuaAPI.xlua_tointeger(L, 2);
                    int _amount = LuaAPI.xlua_tointeger(L, 3);
                    string _itemName = LuaAPI.lua_tostring(L, 4);
                    int _picture = LuaAPI.xlua_tointeger(L, 5);
                    int _quality = LuaAPI.xlua_tointeger(L, 6);
                    int _itemType = LuaAPI.xlua_tointeger(L, 7);

                    gen_to_be_invoked.QueueBagUseReward( _itemId, _amount, _itemName, _picture, _quality, _itemType );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowBloodFight(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowBloodFight(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetBloodFightState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _remaining = LuaAPI.xlua_tointeger(L, 2);
                    int _revives = LuaAPI.xlua_tointeger(L, 3);
                    int _state = LuaAPI.xlua_tointeger(L, 4);
                    int _rewardState = LuaAPI.xlua_tointeger(L, 5);
                    int _chapter = LuaAPI.xlua_tointeger(L, 6);
                    int _level = LuaAPI.xlua_tointeger(L, 7);
                    int _todayMaxLevel = LuaAPI.xlua_tointeger(L, 8);
                    int _historicalMaxStar = LuaAPI.xlua_tointeger(L, 9);
                    int _totalStar = LuaAPI.xlua_tointeger(L, 10);
                    int _todayMaxStar = LuaAPI.xlua_tointeger(L, 11);
                    int _currentStar = LuaAPI.xlua_tointeger(L, 12);

                    gen_to_be_invoked.SetBloodFightState( _remaining, _revives, _state, _rewardState, _chapter, _level, _todayMaxLevel, _historicalMaxStar, _totalStar, _todayMaxStar, _currentStar );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddLocalChatMessage(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _channel = LuaAPI.xlua_tointeger(L, 2);
                    string _content = LuaAPI.lua_tostring(L, 3);

                    gen_to_be_invoked.AddLocalChatMessage( _channel, _content );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddChatMessage(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _channel = LuaAPI.xlua_tointeger(L, 2);
                    double _senderId = LuaAPI.lua_tonumber(L, 3);
                    string _senderName = LuaAPI.lua_tostring(L, 4);
                    int _vip = LuaAPI.xlua_tointeger(L, 5);
                    int _head = LuaAPI.xlua_tointeger(L, 6);
                    int _sex = LuaAPI.xlua_tointeger(L, 7);
                    string _content = LuaAPI.lua_tostring(L, 8);

                    gen_to_be_invoked.AddChatMessage( _channel, _senderId, _senderName, _vip, _head, _sex, _content );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddPrivateChatMessage(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _senderId = LuaAPI.lua_tonumber(L, 2);
                    string _senderName = LuaAPI.lua_tostring(L, 3);
                    int _vip = LuaAPI.xlua_tointeger(L, 4);
                    int _head = LuaAPI.xlua_tointeger(L, 5);
                    int _sex = LuaAPI.xlua_tointeger(L, 6);
                    int _level = LuaAPI.xlua_tointeger(L, 7);
                    double _teamId = LuaAPI.lua_tonumber(L, 8);
                    double _guildId = LuaAPI.lua_tonumber(L, 9);
                    double _recipientId = LuaAPI.lua_tonumber(L, 10);
                    double _serverTime = LuaAPI.lua_tonumber(L, 11);
                    string _content = LuaAPI.lua_tostring(L, 12);

                    gen_to_be_invoked.AddPrivateChatMessage( _senderId, _senderName, _vip, _head, _sex, _level, _teamId, _guildId, _recipientId, _serverTime, _content );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetChatError(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _channel = LuaAPI.xlua_tointeger(L, 2);
                    string _message = LuaAPI.lua_tostring(L, 3);

                    gen_to_be_invoked.SetChatError( _channel, _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddSystemChatMessage(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _content = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.AddSystemChatMessage( _content );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_IsDrawActive(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.IsDrawActive(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowTask(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowTask(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowSettings(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowSettings(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddPlayerExperience(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    uint _amount = LuaAPI.xlua_touint(L, 2);

                    gen_to_be_invoked.AddPlayerExperience( _amount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetPlayerPower(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _value = LuaAPI.lua_tonumber(L, 2);

                    gen_to_be_invoked.SetPlayerPower( _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetPlayerVipLevel(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _value = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.SetPlayerVipLevel( _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetPlayerLevelAndPower(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _level = LuaAPI.xlua_tointeger(L, 2);
                    double _value = LuaAPI.lua_tonumber(L, 3);

                    gen_to_be_invoked.SetPlayerLevelAndPower( _level, _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetPlayerPotential(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    uint _value = LuaAPI.xlua_touint(L, 2);

                    gen_to_be_invoked.SetPlayerPotential( _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetPlayerSoul(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    uint _value = LuaAPI.xlua_touint(L, 2);

                    gen_to_be_invoked.SetPlayerSoul( _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetCurrency(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    double _value = LuaAPI.lua_tonumber(L, 3);

                    gen_to_be_invoked.SetCurrency( _id, _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetCurrency(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.GetCurrency( _id );
                        LuaAPI.lua_pushnumber(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetHudOnlineReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _claimedIndex = LuaAPI.xlua_tointeger(L, 2);
                    int _elapsedSeconds = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.SetHudOnlineReward( _claimedIndex, _elapsedSeconds );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetHudDiscountState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _operation = LuaAPI.xlua_tointeger(L, 2);
                    double _seconds = LuaAPI.lua_tonumber(L, 3);
                    bool _available = LuaAPI.lua_toboolean(L, 4);

                    gen_to_be_invoked.SetHudDiscountState( _operation, _seconds, _available );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetHudRedDot(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _redType = LuaAPI.xlua_tointeger(L, 2);
                    bool _visible = LuaAPI.lua_toboolean(L, 3);

                    gen_to_be_invoked.SetHudRedDot( _redType, _visible );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SynchronizeServerTime(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _todaySeconds = LuaAPI.lua_tonumber(L, 2);
                    double _unixSeconds = LuaAPI.lua_tonumber(L, 3);

                    gen_to_be_invoked.SynchronizeServerTime( _todaySeconds, _unixSeconds );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetServerUnixSeconds(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetServerUnixSeconds(  );
                        LuaAPI.lua_pushnumber(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetServerTodaySeconds(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetServerTodaySeconds(  );
                        LuaAPI.lua_pushnumber(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowLoading(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);


			    int gen_param_count = LuaAPI.lua_gettop(L);

                if(gen_param_count == 4&& (LuaAPI.lua_isnil(L, 2) || LuaAPI.lua_type(L, 2) == LuaTypes.LUA_TSTRING)&& (LuaAPI.lua_isnil(L, 3) || LuaAPI.lua_type(L, 3) == LuaTypes.LUA_TSTRING)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 4))
                {
                    string _key = LuaAPI.lua_tostring(L, 2);
                    string _message = LuaAPI.lua_tostring(L, 3);
                    float _autoClearSeconds = (float)LuaAPI.lua_tonumber(L, 4);

                    gen_to_be_invoked.ShowLoading( _key, _message, _autoClearSeconds );



                    return 0;
                }
                if(gen_param_count == 3&& (LuaAPI.lua_isnil(L, 2) || LuaAPI.lua_type(L, 2) == LuaTypes.LUA_TSTRING)&& (LuaAPI.lua_isnil(L, 3) || LuaAPI.lua_type(L, 3) == LuaTypes.LUA_TSTRING))
                {
                    string _key = LuaAPI.lua_tostring(L, 2);
                    string _message = LuaAPI.lua_tostring(L, 3);

                    gen_to_be_invoked.ShowLoading( _key, _message );



                    return 0;
                }
                if(gen_param_count == 2&& (LuaAPI.lua_isnil(L, 2) || LuaAPI.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
                {
                    string _key = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.ShowLoading( _key );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

            return LuaAPI.luaL_error(L, "invalid arguments to ProjectX.Core.ProjectXApp.ShowLoading!");

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_HideLoading(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _key = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.HideLoading( _key );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowToast(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);


			    int gen_param_count = LuaAPI.lua_gettop(L);

                if(gen_param_count == 3&& (LuaAPI.lua_isnil(L, 2) || LuaAPI.lua_type(L, 2) == LuaTypes.LUA_TSTRING)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 3))
                {
                    string _message = LuaAPI.lua_tostring(L, 2);
                    float _visibleSeconds = (float)LuaAPI.lua_tonumber(L, 3);

                    gen_to_be_invoked.ShowToast( _message, _visibleSeconds );



                    return 0;
                }
                if(gen_param_count == 2&& (LuaAPI.lua_isnil(L, 2) || LuaAPI.lua_type(L, 2) == LuaTypes.LUA_TSTRING))
                {
                    string _message = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.ShowToast( _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

            return LuaAPI.luaL_error(L, "invalid arguments to ProjectX.Core.ProjectXApp.ShowToast!");

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginRewardUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.BeginRewardUpdate( _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddRewardRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    double _id = LuaAPI.lua_tonumber(L, 3);
                    double _amount = LuaAPI.lua_tonumber(L, 4);
                    string _name = LuaAPI.lua_tostring(L, 5);
                    int _picture = LuaAPI.xlua_tointeger(L, 6);
                    int _quality = LuaAPI.xlua_tointeger(L, 7);

                    gen_to_be_invoked.AddRewardRecord( _type, _id, _amount, _name, _picture, _quality );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndRewardUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _title = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.EndRewardUpdate( _title );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SyncHeroSelection(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _heroId = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.SyncHeroSelection( _heroId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetFormationCombatCount(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetFormationCombatCount(  );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetFormationHeroAt(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _position = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.GetFormationHeroAt( _position );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindHeroEquipmentClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BindHeroEquipmentClick(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginHeroEquipmentUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.BeginHeroEquipmentUpdate( _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginHeroEquipmentRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _uid = LuaAPI.lua_tonumber(L, 2);
                    int _templateId = LuaAPI.xlua_tointeger(L, 3);
                    int _formationPosition = LuaAPI.xlua_tointeger(L, 4);
                    double _experience = LuaAPI.lua_tonumber(L, 5);
                    int _baseAttributeType = LuaAPI.xlua_tointeger(L, 6);
                    double _baseAttributeValue = LuaAPI.lua_tonumber(L, 7);
                    int _strengthAttributeType = LuaAPI.xlua_tointeger(L, 8);
                    double _strengthAttributeValue = LuaAPI.lua_tonumber(L, 9);

                    gen_to_be_invoked.BeginHeroEquipmentRecord( _uid, _templateId, _formationPosition, _experience, _baseAttributeType, _baseAttributeValue, _strengthAttributeType, _strengthAttributeValue );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetPendingHeroEquipmentAffix(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _seed = LuaAPI.lua_tonumber(L, 2);
                    int _id = LuaAPI.xlua_tointeger(L, 3);
                    int _tier = LuaAPI.xlua_tointeger(L, 4);
                    int _lockMask = LuaAPI.xlua_tointeger(L, 5);
                    string _key = LuaAPI.lua_tostring(L, 6);
                    string _name = LuaAPI.lua_tostring(L, 7);
                    string _description = LuaAPI.lua_tostring(L, 8);
                    int _value1 = LuaAPI.xlua_tointeger(L, 9);
                    int _value2 = LuaAPI.xlua_tointeger(L, 10);

                    gen_to_be_invoked.SetPendingHeroEquipmentAffix( _seed, _id, _tier, _lockMask, _key, _name, _description, _value1, _value2 );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddHeroEquipmentCultivation(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    int _level = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.AddHeroEquipmentCultivation( _type, _level );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndHeroEquipmentRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndHeroEquipmentRecord(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndHeroEquipmentUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndHeroEquipmentUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_UpsertHeroEquipmentRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.UpsertHeroEquipmentRecord(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_NotifyHeroEquipmentCultivationSuccess(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _operation = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.NotifyHeroEquipmentCultivationSuccess( _operation );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginFaBaoUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.BeginFaBaoUpdate( _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginFaBaoRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _uid = LuaAPI.lua_tonumber(L, 2);
                    int _templateId = LuaAPI.xlua_tointeger(L, 3);
                    int _formationPosition = LuaAPI.xlua_tointeger(L, 4);
                    int _slot = LuaAPI.xlua_tointeger(L, 5);
                    double _experience = LuaAPI.lua_tonumber(L, 6);

                    gen_to_be_invoked.BeginFaBaoRecord( _uid, _templateId, _formationPosition, _slot, _experience );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddFaBaoCultivation(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    int _level = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.AddFaBaoCultivation( _type, _level );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndFaBaoRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndFaBaoRecord(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndFaBaoUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndFaBaoUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetEnhanceMasterLevels(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _formationPosition = LuaAPI.xlua_tointeger(L, 2);
                    int _level1 = LuaAPI.xlua_tointeger(L, 3);
                    int _level2 = LuaAPI.xlua_tointeger(L, 4);
                    int _level3 = LuaAPI.xlua_tointeger(L, 5);
                    int _level4 = LuaAPI.xlua_tointeger(L, 6);
                    int _level5 = LuaAPI.xlua_tointeger(L, 7);
                    int _level6 = LuaAPI.xlua_tointeger(L, 8);

                    gen_to_be_invoked.SetEnhanceMasterLevels( _formationPosition, _level1, _level2, _level3, _level4, _level5, _level6 );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_NotifyEnhanceMasterLevel(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _formationPosition = LuaAPI.xlua_tointeger(L, 2);
                    int _type = LuaAPI.xlua_tointeger(L, 3);
                    int _level = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.NotifyEnhanceMasterLevel( _formationPosition, _type, _level );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_UpsertFaBaoRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.UpsertFaBaoRecord(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetHeroEquipmentFormation(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _uid = LuaAPI.lua_tonumber(L, 2);
                    int _formationPosition = LuaAPI.xlua_tointeger(L, 3);

                        var gen_ret = gen_to_be_invoked.SetHeroEquipmentFormation( _uid, _formationPosition );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetFaBaoFormation(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _uid = LuaAPI.lua_tonumber(L, 2);
                    int _formationPosition = LuaAPI.xlua_tointeger(L, 3);
                    int _slot = LuaAPI.xlua_tointeger(L, 4);

                        var gen_ret = gen_to_be_invoked.SetFaBaoFormation( _uid, _formationPosition, _slot );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetFirstHeroEquipmentUid(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _unwornOnly = LuaAPI.lua_toboolean(L, 2);

                        var gen_ret = gen_to_be_invoked.GetFirstHeroEquipmentUid( _unwornOnly );
                        LuaAPI.lua_pushnumber(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetFirstFaBaoUid(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _unwornOnly = LuaAPI.lua_toboolean(L, 2);

                        var gen_ret = gen_to_be_invoked.GetFirstFaBaoUid( _unwornOnly );
                        LuaAPI.lua_pushnumber(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetHeroEquipmentFormation(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _uid = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.GetHeroEquipmentFormation( _uid );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetHeroEquipmentStrengthLevel(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _uid = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.GetHeroEquipmentStrengthLevel( _uid );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetEquipmentStrengthCost(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _uid = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.GetEquipmentStrengthCost( _uid );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetFaBaoFormation(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _uid = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.GetFaBaoFormation( _uid );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowHeroEquipment(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);


			    int gen_param_count = LuaAPI.lua_gettop(L);

                if(gen_param_count == 2&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 2))
                {
                    int _kind = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.ShowHeroEquipment( _kind );



                    return 0;
                }
                if(gen_param_count == 1)
                {

                    gen_to_be_invoked.ShowHeroEquipment(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

            return LuaAPI.luaL_error(L, "invalid arguments to ProjectX.Core.ProjectXApp.ShowHeroEquipment!");

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginTaskUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.BeginTaskUpdate( _type, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddTaskRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    uint _progress = LuaAPI.xlua_touint(L, 3);
                    int _state = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.AddTaskRecord( _id, _progress, _state );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndTaskUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndTaskUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginTaskClaim(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    int _id = LuaAPI.xlua_tointeger(L, 3);

                        var gen_ret = gen_to_be_invoked.BeginTaskClaim( _type, _id );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_FailTaskClaim(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    int _id = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.FailTaskClaim( _type, _id );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndTaskRewardUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.EndTaskRewardUpdate( _type );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_UpsertTaskRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    int _id = LuaAPI.xlua_tointeger(L, 3);
                    uint _progress = LuaAPI.xlua_touint(L, 4);
                    int _state = LuaAPI.xlua_tointeger(L, 5);

                    gen_to_be_invoked.UpsertTaskRecord( _type, _id, _progress, _state );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_UpsertTaskRecordByDefinition(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    uint _progress = LuaAPI.xlua_touint(L, 3);
                    int _state = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.UpsertTaskRecordByDefinition( _id, _progress, _state );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_MarkTaskClaimed(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    int _id = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.MarkTaskClaimed( _type, _id );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_UpsertTrackedMission(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    string _name = LuaAPI.lua_tostring(L, 3);

                    gen_to_be_invoked.UpsertTrackedMission( _id, _name );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_RemoveTrackedMission(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.RemoveTrackedMission( _id );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_UpdateTaskHotPoint(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    int _state = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.UpdateTaskHotPoint( _type, _state );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetStatus(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _value = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.SetStatus( _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_Complete(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _value = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.Complete( _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_Fail(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _value = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.Fail( _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindPlayerHudControls(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BindPlayerHudControls(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetEquipmentPart(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _templateId = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.GetEquipmentPart( _templateId );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginHeroEquipmentStageChecks(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BeginHeroEquipmentStageChecks(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetHeroEquipmentStageOpen(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _rawStageId = LuaAPI.lua_tonumber(L, 2);
                    int _stars = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.SetHeroEquipmentStageOpen( _rawStageId, _stars );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ApplyJingJieEnvelope(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _json = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.ApplyJingJieEnvelope( _json );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SendJingJieUpgradeRequest(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.SendJingJieUpgradeRequest(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowDongFu(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowDongFu(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetDrawPending(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _kind = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.SetDrawPending( _kind );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginDrawPoolUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.BeginDrawPoolUpdate( _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddDrawPool(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _kind = LuaAPI.xlua_tointeger(L, 2);
                    double _rawTotalDraws = LuaAPI.lua_tonumber(L, 3);
                    double _rawCooldown = LuaAPI.lua_tonumber(L, 4);
                    int _freeTimes = LuaAPI.xlua_tointeger(L, 5);

                    gen_to_be_invoked.AddDrawPool( _kind, _rawTotalDraws, _rawCooldown, _freeTimes );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndDrawPoolUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _validation = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.EndDrawPoolUpdate( _validation );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginDrawResult(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _kind = LuaAPI.xlua_tointeger(L, 2);
                    int _drawType = LuaAPI.xlua_tointeger(L, 3);
                    double _rawTotalDraws = LuaAPI.lua_tonumber(L, 4);
                    int _freeTimes = LuaAPI.xlua_tointeger(L, 5);
                    double _rawCooldown = LuaAPI.lua_tonumber(L, 6);
                    int _expectedGuaranteedCount = LuaAPI.xlua_tointeger(L, 7);

                    gen_to_be_invoked.BeginDrawResult( _kind, _drawType, _rawTotalDraws, _freeTimes, _rawCooldown, _expectedGuaranteedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddDrawGuaranteedReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    double _rawId = LuaAPI.lua_tonumber(L, 3);
                    double _rawAmount = LuaAPI.lua_tonumber(L, 4);
                    int _transformItemId = LuaAPI.xlua_tointeger(L, 5);
                    double _rawTransformAmount = LuaAPI.lua_tonumber(L, 6);
                    string _name = LuaAPI.lua_tostring(L, 7);
                    int _picture = LuaAPI.xlua_tointeger(L, 8);
                    int _quality = LuaAPI.xlua_tointeger(L, 9);

                    gen_to_be_invoked.AddDrawGuaranteedReward( _type, _rawId, _rawAmount, _transformItemId, _rawTransformAmount, _name, _picture, _quality );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddDrawResultReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    double _rawId = LuaAPI.lua_tonumber(L, 3);
                    double _rawAmount = LuaAPI.lua_tonumber(L, 4);
                    int _transformItemId = LuaAPI.xlua_tointeger(L, 5);
                    double _rawTransformAmount = LuaAPI.lua_tonumber(L, 6);
                    string _name = LuaAPI.lua_tostring(L, 7);
                    int _picture = LuaAPI.xlua_tointeger(L, 8);
                    int _quality = LuaAPI.xlua_tointeger(L, 9);

                    gen_to_be_invoked.AddDrawResultReward( _type, _rawId, _rawAmount, _transformItemId, _rawTransformAmount, _name, _picture, _quality );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndDrawResult(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _validation = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.EndDrawResult( _validation );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_IsExpectedDrawFailure(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.IsExpectedDrawFailure(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetDrawError(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _message = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.SetDrawError( _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetEquipmentRedDotPending(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    uint _uid = LuaAPI.xlua_touint(L, 2);
                    int _kind = LuaAPI.xlua_tointeger(L, 3);
                    bool _pending = LuaAPI.lua_toboolean(L, 4);

                    gen_to_be_invoked.SetEquipmentRedDotPending( _uid, _kind, _pending );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetEquipmentFragmentPending(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _itemId = LuaAPI.xlua_tointeger(L, 2);
                    bool _pending = LuaAPI.lua_toboolean(L, 3);

                    gen_to_be_invoked.SetEquipmentFragmentPending( _itemId, _pending );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowFengShenStory(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowFengShenStory(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetFengShenStoryState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _chapterId = LuaAPI.lua_tonumber(L, 2);
                    double _levelId = LuaAPI.lua_tonumber(L, 3);
                    int _count = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.SetFengShenStoryState( _chapterId, _levelId, _count );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetFengShenStoryChallengeResult(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _succeeded = LuaAPI.lua_toboolean(L, 2);
                    string _message = LuaAPI.lua_tostring(L, 3);

                    gen_to_be_invoked.SetFengShenStoryChallengeResult( _succeeded, _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetFengShenStoryFightPush(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _chapterId = LuaAPI.lua_tonumber(L, 2);
                    double _levelId = LuaAPI.lua_tonumber(L, 3);
                    int _count = LuaAPI.xlua_tointeger(L, 4);
                    double _unlockedChapterId = LuaAPI.lua_tonumber(L, 5);
                    double _unlockedLevelId = LuaAPI.lua_tonumber(L, 6);

                    gen_to_be_invoked.SetFengShenStoryFightPush( _chapterId, _levelId, _count, _unlockedChapterId, _unlockedLevelId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearFengShenStoryRewardPush(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ClearFengShenStoryRewardPush(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_PushFengShenStoryReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _type = LuaAPI.lua_tonumber(L, 2);
                    double _id = LuaAPI.lua_tonumber(L, 3);
                    double _amount = LuaAPI.lua_tonumber(L, 4);
                    string _name = LuaAPI.lua_tostring(L, 5);
                    double _picture = LuaAPI.lua_tonumber(L, 6);
                    double _quality = LuaAPI.lua_tonumber(L, 7);

                    gen_to_be_invoked.PushFengShenStoryReward( _type, _id, _amount, _name, _picture, _quality );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowFengShenStoryRewardPush(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowFengShenStoryRewardPush(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowFish(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _functionId = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.ShowFish( _functionId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ConfigureFish(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _sceneId = LuaAPI.xlua_tointeger(L, 2);
                    int _mapId = LuaAPI.xlua_tointeger(L, 3);
                    int _x = LuaAPI.xlua_tointeger(L, 4);
                    int _y = LuaAPI.xlua_tointeger(L, 5);
                    int _direction = LuaAPI.xlua_tointeger(L, 6);
                    bool _flip = LuaAPI.lua_toboolean(L, 7);
                    int _shapeId = LuaAPI.xlua_tointeger(L, 8);
                    double _gold = LuaAPI.lua_tonumber(L, 9);
                    double _goldCost = LuaAPI.lua_tonumber(L, 10);
                    int _minSeconds = LuaAPI.xlua_tointeger(L, 11);
                    int _maxSeconds = LuaAPI.xlua_tointeger(L, 12);
                    int _capacity = LuaAPI.xlua_tointeger(L, 13);
                    int _stackLimit = LuaAPI.xlua_tointeger(L, 14);
                    bool _fishing = LuaAPI.lua_toboolean(L, 15);
                    int _remainingSeconds = LuaAPI.xlua_tointeger(L, 16);

                    gen_to_be_invoked.ConfigureFish( _sceneId, _mapId, _x, _y, _direction, _flip, _shapeId, _gold, _goldCost, _minSeconds, _maxSeconds, _capacity, _stackLimit, _fishing, _remainingSeconds );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginFishBasket(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BeginFishBasket(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddFishBasketSlot(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _slotIndex = LuaAPI.xlua_tointeger(L, 2);
                    int _itemId = LuaAPI.xlua_tointeger(L, 3);
                    int _quantity = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.AddFishBasketSlot( _slotIndex, _itemId, _quantity );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CommitFishBasket(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CommitFishBasket(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginFishCycle(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _duration = LuaAPI.xlua_tointeger(L, 2);
                    int _direction = LuaAPI.xlua_tointeger(L, 3);
                    double _gold = LuaAPI.lua_tonumber(L, 4);

                    gen_to_be_invoked.BeginFishCycle( _duration, _direction, _gold );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CompleteFishCatch(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _itemId = LuaAPI.xlua_tointeger(L, 2);
                    int _slotIndex = LuaAPI.xlua_tointeger(L, 3);
                    int _quantity = LuaAPI.xlua_tointeger(L, 4);
                    bool _discarded = LuaAPI.lua_toboolean(L, 5);
                    int _nextDuration = LuaAPI.xlua_tointeger(L, 6);
                    double _gold = LuaAPI.lua_tonumber(L, 7);

                    gen_to_be_invoked.CompleteFishCatch( _itemId, _slotIndex, _quantity, _discarded, _nextDuration, _gold );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CompleteFishCollect(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _slotIndex = LuaAPI.xlua_tointeger(L, 2);
                    int _itemId = LuaAPI.xlua_tointeger(L, 3);
                    int _quantity = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.CompleteFishCollect( _slotIndex, _itemId, _quantity );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SyncFishTime(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _remainingSeconds = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.SyncFishTime( _remainingSeconds );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CompleteFishStop(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _gold = LuaAPI.lua_tonumber(L, 2);

                    gen_to_be_invoked.CompleteFishStop( _gold );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearFishState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ClearFishState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginFishCollect(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _slotIndex = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.BeginFishCollect( _slotIndex );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_FailFishCollect(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.FailFishCollect(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ExitFishScene(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ExitFishScene(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginFriendListUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _maximum = LuaAPI.xlua_tointeger(L, 2);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.BeginFriendListUpdate( _maximum, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginFriendApplicationUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _maximum = LuaAPI.xlua_tointeger(L, 2);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.BeginFriendApplicationUpdate( _maximum, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddFriendRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);
                    string _name = LuaAPI.lua_tostring(L, 3);
                    int _level = LuaAPI.xlua_tointeger(L, 4);
                    int _sex = LuaAPI.xlua_tointeger(L, 5);
                    int _head = LuaAPI.xlua_tointeger(L, 6);
                    double _power = LuaAPI.lua_tonumber(L, 7);
                    double _offlineSeconds = LuaAPI.lua_tonumber(L, 8);
                    double _guildId = LuaAPI.lua_tonumber(L, 9);
                    string _guildName = LuaAPI.lua_tostring(L, 10);
                    double _intimacy = LuaAPI.lua_tonumber(L, 11);
                    int _sendFlag = LuaAPI.xlua_tointeger(L, 12);

                    gen_to_be_invoked.AddFriendRecord( _id, _name, _level, _sex, _head, _power, _offlineSeconds, _guildId, _guildName, _intimacy, _sendFlag );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndFriendListUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndFriendListUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndFriendApplicationUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndFriendApplicationUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_RemoveFriend(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.RemoveFriend( _id );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_RemoveFriendApplication(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.RemoveFriendApplication( _id );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowFunds(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _functionId = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.ShowFunds( _functionId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginFundsPage(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _rawKind = LuaAPI.xlua_tointeger(L, 2);
                    double _endTime = LuaAPI.lua_tonumber(L, 3);
                    int _boughtPlanId = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.BeginFundsPage( _rawKind, _endTime, _boughtPlanId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginFundPlan(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    int _bought = LuaAPI.xlua_tointeger(L, 3);
                    double _buyTime = LuaAPI.lua_tonumber(L, 4);
                    int _progress = LuaAPI.xlua_tointeger(L, 5);
                    double _rate = LuaAPI.lua_tonumber(L, 6);
                    double _price = LuaAPI.lua_tonumber(L, 7);
                    double _total = LuaAPI.lua_tonumber(L, 8);

                    gen_to_be_invoked.BeginFundPlan( _id, _bought, _buyTime, _progress, _rate, _price, _total );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginFundTier(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _condition = LuaAPI.xlua_tointeger(L, 2);
                    int _state = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.BeginFundTier( _condition, _state );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddFundReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _itemId = LuaAPI.xlua_tointeger(L, 2);
                    double _amount = LuaAPI.lua_tonumber(L, 3);

                    gen_to_be_invoked.AddFundReward( _itemId, _amount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndFundTier(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndFundTier(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndFundPlan(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndFundPlan(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CommitFundsPage(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CommitFundsPage(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_IsGameplayReminderOpen(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.IsGameplayReminderOpen( _id );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetYouLiPending(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.SetYouLiPending( _id );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EnterGameplay(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _functionId = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.EnterGameplay( _functionId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_UpdateGameplayHotPoint(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _rawType = LuaAPI.xlua_tointeger(L, 2);
                    int _rawState = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.UpdateGameplayHotPoint( _rawType, _rawState );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginGuildList(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.BeginGuildList( _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddGuildRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _rank = LuaAPI.xlua_tointeger(L, 2);
                    double _id = LuaAPI.lua_tonumber(L, 3);
                    string _name = LuaAPI.lua_tostring(L, 4);
                    int _level = LuaAPI.xlua_tointeger(L, 5);
                    string _leaderName = LuaAPI.lua_tostring(L, 6);
                    int _memberCount = LuaAPI.xlua_tointeger(L, 7);
                    int _maximumMembers = LuaAPI.xlua_tointeger(L, 8);
                    int _plantedCount = LuaAPI.xlua_tointeger(L, 9);
                    string _notice = LuaAPI.lua_tostring(L, 10);
                    bool _applied = LuaAPI.lua_toboolean(L, 11);
                    int _autoAcceptLevel = LuaAPI.xlua_tointeger(L, 12);

                    gen_to_be_invoked.AddGuildRecord( _rank, _id, _name, _level, _leaderName, _memberCount, _maximumMembers, _plantedCount, _notice, _applied, _autoAcceptLevel );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndGuildList(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndGuildList(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetGuildInfo(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);
                    string _name = LuaAPI.lua_tostring(L, 3);
                    string _leaderName = LuaAPI.lua_tostring(L, 4);
                    int _level = LuaAPI.xlua_tointeger(L, 5);
                    int _legacyId = LuaAPI.xlua_tointeger(L, 6);
                    int _memberCount = LuaAPI.xlua_tointeger(L, 7);
                    double _prosperity = LuaAPI.lua_tonumber(L, 8);
                    string _notice = LuaAPI.lua_tostring(L, 9);
                    string _slogan = LuaAPI.lua_tostring(L, 10);
                    int _autoAcceptLevel = LuaAPI.xlua_tointeger(L, 11);

                    gen_to_be_invoked.SetGuildInfo( _id, _name, _leaderName, _level, _legacyId, _memberCount, _prosperity, _notice, _slogan, _autoAcceptLevel );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginGuildMembers(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.BeginGuildMembers( _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddGuildMember(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _roleId = LuaAPI.lua_tonumber(L, 2);
                    string _name = LuaAPI.lua_tostring(L, 3);
                    int _level = LuaAPI.xlua_tointeger(L, 4);
                    int _rank = LuaAPI.xlua_tointeger(L, 5);
                    int _head = LuaAPI.xlua_tointeger(L, 6);
                    double _contribution = LuaAPI.lua_tonumber(L, 7);
                    int _sex = LuaAPI.xlua_tointeger(L, 8);
                    double _power = LuaAPI.lua_tonumber(L, 9);
                    int _vip = LuaAPI.xlua_tointeger(L, 10);
                    double _lastOfflineSeconds = LuaAPI.lua_tonumber(L, 11);
                    double _dailyActivity = LuaAPI.lua_tonumber(L, 12);

                    gen_to_be_invoked.AddGuildMember( _roleId, _name, _level, _rank, _head, _contribution, _sex, _power, _vip, _lastOfflineSeconds, _dailyActivity );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndGuildMembers(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndGuildMembers(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearGuildState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ClearGuildState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetGuildError(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _message = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.SetGuildError( _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowHappyWheel(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _functionId = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.ShowHappyWheel( _functionId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginHappyWheelState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BeginHappyWheelState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddHappyWheelReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    double _amount = LuaAPI.lua_tonumber(L, 3);
                    int _featured = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.AddHappyWheelReward( _type, _amount, _featured );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddHappyWheelHistory(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _value = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.AddHappyWheelHistory( _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CommitHappyWheelState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _score = LuaAPI.lua_tonumber(L, 2);
                    double _activitySeconds = LuaAPI.lua_tonumber(L, 3);
                    double _resetSeconds = LuaAPI.lua_tonumber(L, 4);
                    int _costItemId = LuaAPI.xlua_tointeger(L, 5);
                    int _singleDrawCount = LuaAPI.xlua_tointeger(L, 6);
                    int _singleKeyCost = LuaAPI.xlua_tointeger(L, 7);
                    int _multiDrawCount = LuaAPI.xlua_tointeger(L, 8);
                    int _multiKeyCost = LuaAPI.xlua_tointeger(L, 9);
                    int _scorePerDraw = LuaAPI.xlua_tointeger(L, 10);
                    int _historyLimit = LuaAPI.xlua_tointeger(L, 11);

                    gen_to_be_invoked.CommitHappyWheelState( _score, _activitySeconds, _resetSeconds, _costItemId, _singleDrawCount, _singleKeyCost, _multiDrawCount, _multiKeyCost, _scorePerDraw, _historyLimit );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginHappyWheelSpin(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _drawType = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.BeginHappyWheelSpin( _drawType );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginHappyWheelSpinResult(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _score = LuaAPI.lua_tonumber(L, 2);
                    int _selectedIndex = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.BeginHappyWheelSpinResult( _score, _selectedIndex );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddHappyWheelSpinHistory(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _value = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.AddHappyWheelSpinHistory( _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddHappyWheelSpinIndex(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _index = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.AddHappyWheelSpinIndex( _index );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CommitHappyWheelSpinResult(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CommitHappyWheelSpinResult(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_FailHappyWheelSpin(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.FailHappyWheelSpin(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearHappyWheelState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ClearHappyWheelState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ApplyHeroBuildSelection(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _hero = LuaAPI.xlua_tointeger(L, 2);
                    int _branch = LuaAPI.xlua_tointeger(L, 3);
                    int _strategy = LuaAPI.xlua_tointeger(L, 4);
                    int _available = LuaAPI.xlua_tointeger(L, 5);
                    int _effectiveBranch = LuaAPI.xlua_tointeger(L, 6);
                    int _effectiveStrategy = LuaAPI.xlua_tointeger(L, 7);
                    bool _success = LuaAPI.lua_toboolean(L, 8);
                    string _error = LuaAPI.lua_tostring(L, 9);
                    bool _save = LuaAPI.lua_toboolean(L, 10);

                        var gen_ret = gen_to_be_invoked.ApplyHeroBuildSelection( _hero, _branch, _strategy, _available, _effectiveBranch, _effectiveStrategy, _success, _error, _save );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearHeroBuildSelections(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ClearHeroBuildSelections(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginHeroUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _followHeroId = LuaAPI.xlua_tointeger(L, 2);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.BeginHeroUpdate( _followHeroId, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddHeroRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);


			    int gen_param_count = LuaAPI.lua_gettop(L);

                if(gen_param_count == 22&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 2)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 3)&& (LuaAPI.lua_isnil(L, 4) || LuaAPI.lua_type(L, 4) == LuaTypes.LUA_TSTRING)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 5)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 6)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 7)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 8)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 9)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 10)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 11)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 12)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 13)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 14)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 15)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 16)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 17)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 18)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 19)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 20)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 21)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 22))
                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    int _fightPosition = LuaAPI.xlua_tointeger(L, 3);
                    string _name = LuaAPI.lua_tostring(L, 4);
                    int _star = LuaAPI.xlua_tointeger(L, 5);
                    int _breakLevel = LuaAPI.xlua_tointeger(L, 6);
                    int _level = LuaAPI.xlua_tointeger(L, 7);
                    double _experience = LuaAPI.lua_tonumber(L, 8);
                    double _maxExperience = LuaAPI.lua_tonumber(L, 9);
                    double _power = LuaAPI.lua_tonumber(L, 10);
                    double _attack = LuaAPI.lua_tonumber(L, 11);
                    double _physicalDefense = LuaAPI.lua_tonumber(L, 12);
                    double _magicDefense = LuaAPI.lua_tonumber(L, 13);
                    double _health = LuaAPI.lua_tonumber(L, 14);
                    double _speed = LuaAPI.lua_tonumber(L, 15);
                    double _currentHealth = LuaAPI.lua_tonumber(L, 16);
                    int _cultivationLevel = LuaAPI.xlua_tointeger(L, 17);
                    int _cultivationAttack = LuaAPI.xlua_tointeger(L, 18);
                    int _cultivationPhysicalDefense = LuaAPI.xlua_tointeger(L, 19);
                    int _cultivationMagicDefense = LuaAPI.xlua_tointeger(L, 20);
                    int _cultivationHealth = LuaAPI.xlua_tointeger(L, 21);
                    int _primarySkillLevel = LuaAPI.xlua_tointeger(L, 22);

                    gen_to_be_invoked.AddHeroRecord( _id, _fightPosition, _name, _star, _breakLevel, _level, _experience, _maxExperience, _power, _attack, _physicalDefense, _magicDefense, _health, _speed, _currentHealth, _cultivationLevel, _cultivationAttack, _cultivationPhysicalDefense, _cultivationMagicDefense, _cultivationHealth, _primarySkillLevel );



                    return 0;
                }
                if(gen_param_count == 21&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 2)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 3)&& (LuaAPI.lua_isnil(L, 4) || LuaAPI.lua_type(L, 4) == LuaTypes.LUA_TSTRING)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 5)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 6)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 7)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 8)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 9)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 10)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 11)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 12)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 13)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 14)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 15)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 16)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 17)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 18)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 19)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 20)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 21))
                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    int _fightPosition = LuaAPI.xlua_tointeger(L, 3);
                    string _name = LuaAPI.lua_tostring(L, 4);
                    int _star = LuaAPI.xlua_tointeger(L, 5);
                    int _breakLevel = LuaAPI.xlua_tointeger(L, 6);
                    int _level = LuaAPI.xlua_tointeger(L, 7);
                    double _experience = LuaAPI.lua_tonumber(L, 8);
                    double _maxExperience = LuaAPI.lua_tonumber(L, 9);
                    double _power = LuaAPI.lua_tonumber(L, 10);
                    double _attack = LuaAPI.lua_tonumber(L, 11);
                    double _physicalDefense = LuaAPI.lua_tonumber(L, 12);
                    double _magicDefense = LuaAPI.lua_tonumber(L, 13);
                    double _health = LuaAPI.lua_tonumber(L, 14);
                    double _speed = LuaAPI.lua_tonumber(L, 15);
                    double _currentHealth = LuaAPI.lua_tonumber(L, 16);
                    int _cultivationLevel = LuaAPI.xlua_tointeger(L, 17);
                    int _cultivationAttack = LuaAPI.xlua_tointeger(L, 18);
                    int _cultivationPhysicalDefense = LuaAPI.xlua_tointeger(L, 19);
                    int _cultivationMagicDefense = LuaAPI.xlua_tointeger(L, 20);
                    int _cultivationHealth = LuaAPI.xlua_tointeger(L, 21);

                    gen_to_be_invoked.AddHeroRecord( _id, _fightPosition, _name, _star, _breakLevel, _level, _experience, _maxExperience, _power, _attack, _physicalDefense, _magicDefense, _health, _speed, _currentHealth, _cultivationLevel, _cultivationAttack, _cultivationPhysicalDefense, _cultivationMagicDefense, _cultivationHealth );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

            return LuaAPI.luaL_error(L, "invalid arguments to ProjectX.Core.ProjectXApp.AddHeroRecord!");

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetHeroPower(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.GetHeroPower( _id );
                        LuaAPI.lua_pushnumber(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetHeroAttack(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.GetHeroAttack( _id );
                        LuaAPI.lua_pushnumber(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetHeroHealth(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.GetHeroHealth( _id );
                        LuaAPI.lua_pushnumber(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetPlayerPower(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetPlayerPower(  );
                        LuaAPI.lua_pushnumber(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndHeroUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndHeroUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginHeroRebirthResponse(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _operation = LuaAPI.xlua_tointeger(L, 2);
                    int _heroId = LuaAPI.xlua_tointeger(L, 3);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.BeginHeroRebirthResponse( _operation, _heroId, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddHeroRebirthReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    double _id = LuaAPI.lua_tonumber(L, 3);
                    double _quantity = LuaAPI.lua_tonumber(L, 4);

                    gen_to_be_invoked.AddHeroRebirthReward( _type, _id, _quantity );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndHeroRebirthResponse(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _operation = LuaAPI.xlua_tointeger(L, 2);
                    int _heroId = LuaAPI.xlua_tointeger(L, 3);
                    bool _success = LuaAPI.lua_toboolean(L, 4);
                    string _error = LuaAPI.lua_tostring(L, 5);

                    gen_to_be_invoked.EndHeroRebirthResponse( _operation, _heroId, _success, _error );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginHeroBookSnapshot(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _level = LuaAPI.xlua_tointeger(L, 2);
                    double _score = LuaAPI.lua_tonumber(L, 3);
                    double _nextStart = LuaAPI.lua_tonumber(L, 4);
                    double _nextEnd = LuaAPI.lua_tonumber(L, 5);
                    int _expectedHeroCount = LuaAPI.xlua_tointeger(L, 6);

                    gen_to_be_invoked.BeginHeroBookSnapshot( _level, _score, _nextStart, _nextEnd, _expectedHeroCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddHeroBookEntry(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _heroId = LuaAPI.xlua_tointeger(L, 2);
                    int _star = LuaAPI.xlua_tointeger(L, 3);
                    int _score = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.AddHeroBookEntry( _heroId, _star, _score );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddHeroBookAttribute(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _group = LuaAPI.xlua_tointeger(L, 2);
                    int _type = LuaAPI.xlua_tointeger(L, 3);
                    double _value = LuaAPI.lua_tonumber(L, 4);

                    gen_to_be_invoked.AddHeroBookAttribute( _group, _type, _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndHeroBookSnapshot(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndHeroBookSnapshot(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginHeroBookUpgrade(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _heroId = LuaAPI.xlua_tointeger(L, 2);
                    int _star = LuaAPI.xlua_tointeger(L, 3);
                    int _addedScore = LuaAPI.xlua_tointeger(L, 4);
                    int _bookLevel = LuaAPI.xlua_tointeger(L, 5);

                    gen_to_be_invoked.BeginHeroBookUpgrade( _heroId, _star, _addedScore, _bookLevel );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddHeroBookUpgradeAttribute(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _group = LuaAPI.xlua_tointeger(L, 2);
                    int _type = LuaAPI.xlua_tointeger(L, 3);
                    double _value = LuaAPI.lua_tonumber(L, 4);

                    gen_to_be_invoked.AddHeroBookUpgradeAttribute( _group, _type, _value );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndHeroBookUpgrade(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _heroId = LuaAPI.xlua_tointeger(L, 2);
                    int _star = LuaAPI.xlua_tointeger(L, 3);
                    int _addedScore = LuaAPI.xlua_tointeger(L, 4);
                    int _bookLevel = LuaAPI.xlua_tointeger(L, 5);
                    bool _success = LuaAPI.lua_toboolean(L, 6);
                    string _error = LuaAPI.lua_tostring(L, 7);

                    gen_to_be_invoked.EndHeroBookUpgrade( _heroId, _star, _addedScore, _bookLevel, _success, _error );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginFormationUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _activeId = LuaAPI.xlua_tointeger(L, 2);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.BeginFormationUpdate( _activeId, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddFormationRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    int _level = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.AddFormationRecord( _id, _level );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddFormationDisplayHero(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _index = LuaAPI.xlua_tointeger(L, 2);
                    int _heroId = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.AddFormationDisplayHero( _index, _heroId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddFormationCombatHero(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _index = LuaAPI.xlua_tointeger(L, 2);
                    int _heroId = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.AddFormationCombatHero( _index, _heroId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndFormationUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);


			    int gen_param_count = LuaAPI.lua_gettop(L);

                if(gen_param_count == 2&& LuaTypes.LUA_TBOOLEAN == LuaAPI.lua_type(L, 2))
                {
                    bool _suppressNavigation = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.EndFormationUpdate( _suppressNavigation );



                    return 0;
                }
                if(gen_param_count == 1)
                {

                    gen_to_be_invoked.EndFormationUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

            return LuaAPI.luaL_error(L, "invalid arguments to ProjectX.Core.ProjectXApp.EndFormationUpdate!");

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_IsHeroBookUnlocked(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.IsHeroBookUnlocked(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CanUpgradeHeroBook(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _heroId = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.CanUpgradeHeroBook( _heroId );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetHeroBookPending(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _heroId = LuaAPI.xlua_tointeger(L, 2);
                    bool _pending = LuaAPI.lua_toboolean(L, 3);

                    gen_to_be_invoked.SetHeroBookPending( _heroId, _pending );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetFormationUpgradePending(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    bool _pending = LuaAPI.lua_toboolean(L, 3);

                    gen_to_be_invoked.SetFormationUpgradePending( _id, _pending );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetHeroComposePending(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _fragmentId = LuaAPI.xlua_tointeger(L, 2);
                    bool _pending = LuaAPI.lua_toboolean(L, 3);

                    gen_to_be_invoked.SetHeroComposePending( _fragmentId, _pending );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_TrackTargetWin(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _node = LuaAPI.lua_tonumber(L, 2);
                    int _complete = LuaAPI.xlua_tointeger(L, 3);
                    int _salvaged = LuaAPI.xlua_tointeger(L, 4);
                    int _converted = LuaAPI.xlua_tointeger(L, 5);
                    double _first = LuaAPI.lua_tonumber(L, 6);
                    double _extra = LuaAPI.lua_tonumber(L, 7);
                    int _count = LuaAPI.xlua_tointeger(L, 8);

                        var gen_ret = gen_to_be_invoked.TrackTargetWin( _node, _complete, _salvaged, _converted, _first, _extra, _count );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_TrackTargetDefeat(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _node = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.TrackTargetDefeat( _node );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowJingJie(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowJingJie(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ApplyJingJieCurrent(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.ApplyJingJieCurrent( _id );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginJingJieUpgrade(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.BeginJingJieUpgrade(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CompleteJingJieUpgrade(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    string _serverMessage = LuaAPI.lua_tostring(L, 3);

                    gen_to_be_invoked.CompleteJingJieUpgrade( _id, _serverMessage );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_FailJingJieUpgrade(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _message = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.FailJingJieUpgrade( _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearJingJieState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ClearJingJieState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowKunLun(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowKunLun(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginKunLunState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _floor = LuaAPI.xlua_tointeger(L, 2);
                    int _fights = LuaAPI.xlua_tointeger(L, 3);
                    int _buys = LuaAPI.xlua_tointeger(L, 4);
                    int _position = LuaAPI.xlua_tointeger(L, 5);

                    gen_to_be_invoked.BeginKunLunState( _floor, _fights, _buys, _position );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddKunLunEnemy(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _position = LuaAPI.xlua_tointeger(L, 2);
                    double _roleId = LuaAPI.lua_tonumber(L, 3);
                    string _name = LuaAPI.lua_tostring(L, 4);
                    int _profession = LuaAPI.xlua_tointeger(L, 5);
                    int _sex = LuaAPI.xlua_tointeger(L, 6);
                    int _level = LuaAPI.xlua_tointeger(L, 7);
                    double _power = LuaAPI.lua_tonumber(L, 8);
                    int _robot = LuaAPI.xlua_tointeger(L, 9);
                    int _state = LuaAPI.xlua_tointeger(L, 10);
                    int _healthPercent = LuaAPI.xlua_tointeger(L, 11);

                    gen_to_be_invoked.AddKunLunEnemy( _position, _roleId, _name, _profession, _sex, _level, _power, _robot, _state, _healthPercent );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CommitKunLunState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CommitKunLunState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ReturnToLogin(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ReturnToLogin(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_InitializePlayer(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    uint _roleId = LuaAPI.xlua_touint(L, 2);
                    string _name = LuaAPI.lua_tostring(L, 3);
                    int _sex = LuaAPI.xlua_tointeger(L, 4);
                    int _model = LuaAPI.xlua_tointeger(L, 5);
                    int _head = LuaAPI.xlua_tointeger(L, 6);
                    int _level = LuaAPI.xlua_tointeger(L, 7);
                    double _experience = LuaAPI.lua_tonumber(L, 8);
                    double _power = LuaAPI.lua_tonumber(L, 9);
                    int _money = LuaAPI.xlua_tointeger(L, 10);
                    int _premium = LuaAPI.xlua_tointeger(L, 11);
                    int _boundPremium = LuaAPI.xlua_tointeger(L, 12);
                    uint _potential = LuaAPI.xlua_touint(L, 13);
                    uint _soul = LuaAPI.xlua_touint(L, 14);
                    int _packageCapacity = LuaAPI.xlua_tointeger(L, 15);
                    uint _guildContribution = LuaAPI.xlua_touint(L, 16);
                    bool _createdRole = LuaAPI.lua_toboolean(L, 17);

                    gen_to_be_invoked.InitializePlayer( _roleId, _name, _sex, _model, _head, _level, _experience, _power, _money, _premium, _boundPremium, _potential, _soul, _packageCapacity, _guildContribution, _createdRole );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowLoginUi(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowLoginUi(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindLoginClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindLoginClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowRoleCreateUi(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowRoleCreateUi(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindRoleCreateClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindRoleCreateClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ApplyRoleNameCandidates(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _first = LuaAPI.lua_tostring(L, 2);
                    string _second = LuaAPI.lua_tostring(L, 3);
                    string _third = LuaAPI.lua_tostring(L, 4);

                    gen_to_be_invoked.ApplyRoleNameCandidates( _first, _second, _third );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowLoginError(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _detail = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.ShowLoginError( _detail );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginMailUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.BeginMailUpdate( _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginMailRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);
                    double _fromId = LuaAPI.lua_tonumber(L, 3);
                    string _sender = LuaAPI.lua_tostring(L, 4);
                    double _expireAt = LuaAPI.lua_tonumber(L, 5);
                    string _message = LuaAPI.lua_tostring(L, 6);
                    int _expectedAttachmentCount = LuaAPI.xlua_tointeger(L, 7);

                    gen_to_be_invoked.BeginMailRecord( _id, _fromId, _sender, _expireAt, _message, _expectedAttachmentCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddMailAttachment(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    double _id = LuaAPI.lua_tonumber(L, 3);
                    double _amount = LuaAPI.lua_tonumber(L, 4);
                    string _name = LuaAPI.lua_tostring(L, 5);
                    int _picture = LuaAPI.xlua_tointeger(L, 6);
                    int _quality = LuaAPI.xlua_tointeger(L, 7);

                    gen_to_be_invoked.AddMailAttachment( _type, _id, _amount, _name, _picture, _quality );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndMailRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndMailRecord(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndMailUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndMailUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SelectMail(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.SelectMail( _id );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_IsMailRead(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.IsMailRead( _id );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetMailAttachmentCount(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.GetMailAttachmentCount( _id );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_HasMail(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.HasMail( _id );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_MoveMailToHistory(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.MoveMailToHistory( _id );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_DeleteLocalMail(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.DeleteLocalMail( _id );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_DeleteAllLocalMails(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.DeleteAllLocalMails(  );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowMainUi(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowMainUi(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindBagClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindBagClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindSettingsClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BindSettingsClick(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindTaskClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindTaskClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindHeroClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindHeroClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindMailClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindMailClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowMail(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowMail(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindWelfareClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindWelfareClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindActivityClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindActivityClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindDrawClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindDrawClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindGameplayClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindGameplayClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowFriend(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowFriend(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowChat(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowChat(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowTeam(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowTeam(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowGuild(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowGuild(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowWorld(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowWorld(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowWelfare(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowWelfare(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowActivity(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowActivity(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowDraw(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowDraw(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowGameplay(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowGameplay(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindShopClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindShopClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowShop(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowShop(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindFriendClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindFriendClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindChatClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindChatClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindTeamClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindTeamClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindGuildClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindGuildClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BindWorldClick(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _autoInvoke = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.BindWorldClick( _autoInvoke );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowMoneyTree(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _functionId = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.ShowMoneyTree( _functionId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginMoneyTreeState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BeginMoneyTreeState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddMoneyTreeRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    int _usedCount = LuaAPI.xlua_tointeger(L, 3);
                    int _freeCount = LuaAPI.xlua_tointeger(L, 4);
                    int _maxCount = LuaAPI.xlua_tointeger(L, 5);
                    int _costType = LuaAPI.xlua_tointeger(L, 6);
                    double _costValue = LuaAPI.lua_tonumber(L, 7);
                    int _rewardType = LuaAPI.xlua_tointeger(L, 8);
                    double _rewardValue = LuaAPI.lua_tonumber(L, 9);

                    gen_to_be_invoked.AddMoneyTreeRecord( _type, _usedCount, _freeCount, _maxCount, _costType, _costValue, _rewardType, _rewardValue );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CommitMoneyTreeState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CommitMoneyTreeState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginMoneyTreeShake(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.BeginMoneyTreeShake( _type );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CompleteMoneyTreeShake(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    int _usedCount = LuaAPI.xlua_tointeger(L, 3);
                    int _freeCount = LuaAPI.xlua_tointeger(L, 4);
                    int _maxCount = LuaAPI.xlua_tointeger(L, 5);
                    int _costType = LuaAPI.xlua_tointeger(L, 6);
                    double _costValue = LuaAPI.lua_tonumber(L, 7);
                    int _rewardType = LuaAPI.xlua_tointeger(L, 8);
                    double _rewardValue = LuaAPI.lua_tonumber(L, 9);

                    gen_to_be_invoked.CompleteMoneyTreeShake( _type, _usedCount, _freeCount, _maxCount, _costType, _costValue, _rewardType, _rewardValue );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_FailMoneyTreeShake(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.FailMoneyTreeShake( _type );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearMoneyTreeState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ClearMoneyTreeState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetMonopolyReminderState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _entries = LuaAPI.lua_tonumber(L, 2);
                    double _rolls = LuaAPI.lua_tonumber(L, 3);
                    int _eventState = LuaAPI.xlua_tointeger(L, 4);
                    bool _hasBoard = LuaAPI.lua_toboolean(L, 5);

                    gen_to_be_invoked.SetMonopolyReminderState( _entries, _rolls, _eventState, _hasBoard );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetMonopolyReminderPending(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _pending = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.SetMonopolyReminderPending( _pending );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowMonopoly(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _functionId = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.ShowMonopoly( _functionId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_RejectMonopolyEntry(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _detail = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.RejectMonopolyEntry( _detail );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginMonopolyBoard(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _timediff = LuaAPI.lua_tonumber(L, 2);
                    double _exp = LuaAPI.lua_tonumber(L, 3);
                    double _coin = LuaAPI.lua_tonumber(L, 4);
                    double _gold = LuaAPI.lua_tonumber(L, 5);
                    double _rollMax = LuaAPI.lua_tonumber(L, 6);
                    double _rollUse = LuaAPI.lua_tonumber(L, 7);
                    double _monsterMax = LuaAPI.lua_tonumber(L, 8);
                    double _monsterKill = LuaAPI.lua_tonumber(L, 9);
                    double _cellCount = LuaAPI.lua_tonumber(L, 10);
                    double _current = LuaAPI.lua_tonumber(L, 11);

                    gen_to_be_invoked.BeginMonopolyBoard( _timediff, _exp, _coin, _gold, _rollMax, _rollUse, _monsterMax, _monsterKill, _cellCount, _current );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddMonopolyCell(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);
                    double _eventId = LuaAPI.lua_tonumber(L, 3);
                    double _eventCount = LuaAPI.lua_tonumber(L, 4);
                    double _roleId = LuaAPI.lua_tonumber(L, 5);
                    double _career = LuaAPI.lua_tonumber(L, 6);
                    double _level = LuaAPI.lua_tonumber(L, 7);
                    double _sex = LuaAPI.lua_tonumber(L, 8);
                    double _power = LuaAPI.lua_tonumber(L, 9);
                    string _name = LuaAPI.lua_tostring(L, 10);
                    double _awardType = LuaAPI.lua_tonumber(L, 11);
                    double _awardAmount = LuaAPI.lua_tonumber(L, 12);

                    gen_to_be_invoked.AddMonopolyCell( _id, _eventId, _eventCount, _roleId, _career, _level, _sex, _power, _name, _awardType, _awardAmount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CommitMonopolyBoard(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CommitMonopolyBoard(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CompleteMonopolyRoll(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _destination = LuaAPI.lua_tonumber(L, 2);
                    double _dice = LuaAPI.lua_tonumber(L, 3);
                    double _maximum = LuaAPI.lua_tonumber(L, 4);
                    double _remaining = LuaAPI.lua_tonumber(L, 5);

                    gen_to_be_invoked.CompleteMonopolyRoll( _destination, _dice, _maximum, _remaining );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ResolveMonopolyEvent(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _eventId = LuaAPI.lua_tonumber(L, 2);
                    double _target = LuaAPI.lua_tonumber(L, 3);

                    gen_to_be_invoked.ResolveMonopolyEvent( _eventId, _target );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginMonopolyFinishRewards(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BeginMonopolyFinishRewards(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddMonopolyFinishReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _type = LuaAPI.lua_tonumber(L, 2);
                    double _id = LuaAPI.lua_tonumber(L, 3);
                    double _amount = LuaAPI.lua_tonumber(L, 4);

                    gen_to_be_invoked.AddMonopolyFinishReward( _type, _id, _amount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CompleteMonopolyFinish(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CompleteMonopolyFinish(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_UpdateMonopolyRewards(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _exp = LuaAPI.lua_tonumber(L, 2);
                    double _coin = LuaAPI.lua_tonumber(L, 3);
                    double _gold = LuaAPI.lua_tonumber(L, 4);

                    gen_to_be_invoked.UpdateMonopolyRewards( _exp, _coin, _gold );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CompleteMonopolyBuy(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _maximum = LuaAPI.lua_tonumber(L, 2);
                    double _remaining = LuaAPI.lua_tonumber(L, 3);

                    gen_to_be_invoked.CompleteMonopolyBuy( _maximum, _remaining );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CompleteMonopolyBattle(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _win = LuaAPI.lua_tonumber(L, 2);
                    double _destination = LuaAPI.lua_tonumber(L, 3);
                    double _exp = LuaAPI.lua_tonumber(L, 4);
                    double _coin = LuaAPI.lua_tonumber(L, 5);
                    double _gold = LuaAPI.lua_tonumber(L, 6);
                    double _maxKill = LuaAPI.lua_tonumber(L, 7);
                    double _curKill = LuaAPI.lua_tonumber(L, 8);
                    double _stars = LuaAPI.lua_tonumber(L, 9);
                    string _rewards = LuaAPI.lua_tostring(L, 10);

                    gen_to_be_invoked.CompleteMonopolyBattle( _win, _destination, _exp, _coin, _gold, _maxKill, _curKill, _stars, _rewards );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CompleteMonopolyHand(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _result = LuaAPI.lua_tonumber(L, 2);
                    string _detail = LuaAPI.lua_tostring(L, 3);

                    gen_to_be_invoked.CompleteMonopolyHand( _result, _detail );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_FailMonopolyOperation(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _code = LuaAPI.lua_tonumber(L, 2);
                    string _detail = LuaAPI.lua_tostring(L, 3);

                    gen_to_be_invoked.FailMonopolyOperation( _code, _detail );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowMonopolyGuard(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowMonopolyGuard(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearMonopolyState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ClearMonopolyState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowMonopolyBuy(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _useType = LuaAPI.lua_tonumber(L, 2);
                    double _price = LuaAPI.lua_tonumber(L, 3);
                    double _bought = LuaAPI.lua_tonumber(L, 4);
                    double _maximum = LuaAPI.lua_tonumber(L, 5);

                    gen_to_be_invoked.ShowMonopolyBuy( _useType, _price, _bought, _maximum );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CloseMonopolyFromServer(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CloseMonopolyFromServer(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_HandleBack(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.HandleBack(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_Reconnect(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.Reconnect(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_Send(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    ProjectX.Network.LegacyTcpMessage _message = (ProjectX.Network.LegacyTcpMessage)translator.GetObject(L, 2, typeof(ProjectX.Network.LegacyTcpMessage));

                    gen_to_be_invoked.Send( _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SendUntracked(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    ProjectX.Network.LegacyTcpMessage _message = (ProjectX.Network.LegacyTcpMessage)translator.GetObject(L, 2, typeof(ProjectX.Network.LegacyTcpMessage));

                    gen_to_be_invoked.SendUntracked( _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginGameNotice(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.BeginGameNotice( _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddGameNotice(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _title = LuaAPI.lua_tostring(L, 2);
                    string _text = LuaAPI.lua_tostring(L, 3);
                    int _id = LuaAPI.xlua_tointeger(L, 4);
                    int _operationType = LuaAPI.xlua_tointeger(L, 5);

                    gen_to_be_invoked.AddGameNotice( _title, _text, _id, _operationType );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowGameNotice(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowGameNotice(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CloseGameNotice(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CloseGameNotice(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_InvokeGameNoticeClose(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.InvokeGameNoticeClose(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowResourceRecovery(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowResourceRecovery(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginResourceRecoveryState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BeginResourceRecoveryState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginResourceRecoveryRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _functionId = LuaAPI.xlua_tointeger(L, 2);
                    int _leftTimes = LuaAPI.xlua_tointeger(L, 3);
                    int _costId = LuaAPI.xlua_tointeger(L, 4);
                    int _costSubtype = LuaAPI.xlua_tointeger(L, 5);
                    double _costAmount = LuaAPI.lua_tonumber(L, 6);

                    gen_to_be_invoked.BeginResourceRecoveryRecord( _functionId, _leftTimes, _costId, _costSubtype, _costAmount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddResourceRecoveryReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _itemId = LuaAPI.xlua_tointeger(L, 2);
                    int _subtype = LuaAPI.xlua_tointeger(L, 3);
                    double _amount = LuaAPI.lua_tonumber(L, 4);

                    gen_to_be_invoked.AddResourceRecoveryReward( _itemId, _subtype, _amount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndResourceRecoveryRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndResourceRecoveryRecord(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CommitResourceRecoveryState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CommitResourceRecoveryState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_NotifyPlayerLevelUp(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _previousLevel = LuaAPI.xlua_tointeger(L, 2);
                    int _currentLevel = LuaAPI.xlua_tointeger(L, 3);
                    double _staminaBefore = LuaAPI.lua_tonumber(L, 4);
                    double _staminaAfter = LuaAPI.lua_tonumber(L, 5);

                    gen_to_be_invoked.NotifyPlayerLevelUp( _previousLevel, _currentLevel, _staminaBefore, _staminaAfter );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_IsAutomation(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.IsAutomation(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_HasCommandLineFlag(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _flag = LuaAPI.lua_tostring(L, 2);

                        var gen_ret = gen_to_be_invoked.HasCommandLineFlag( _flag );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetLocalUserId(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetLocalUserId(  );
                        LuaAPI.xlua_pushuint(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetRoleName(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetRoleName(  );
                        LuaAPI.lua_pushstring(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetRoleSex(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetRoleSex(  );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetPlayerRoleId(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetPlayerRoleId(  );
                        LuaAPI.xlua_pushuint(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowSevenDay(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowSevenDay(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginSevenDayState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BeginSevenDayState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddSevenDayTask(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    double _progress = LuaAPI.lua_tonumber(L, 3);
                    int _state = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.AddSevenDayTask( _id, _progress, _state );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CommitSevenDayState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CommitSevenDayState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginSevenDayClaim(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);

                        var gen_ret = gen_to_be_invoked.BeginSevenDayClaim( _id );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CompleteSevenDayClaim(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    bool _success = LuaAPI.lua_toboolean(L, 3);
                    string _error = LuaAPI.lua_tostring(L, 4);

                    gen_to_be_invoked.CompleteSevenDayClaim( _id, _success, _error );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearSevenDayState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ClearSevenDayState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetShopDisplayItemId(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.GetShopDisplayItemId( _id );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginShopUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    int _refreshTimes = LuaAPI.xlua_tointeger(L, 3);
                    int _freeRefreshTimes = LuaAPI.xlua_tointeger(L, 4);
                    int _refreshRemainingSeconds = LuaAPI.xlua_tointeger(L, 5);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 6);

                    gen_to_be_invoked.BeginShopUpdate( _type, _refreshTimes, _freeRefreshTimes, _refreshRemainingSeconds, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddShopRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _grid = LuaAPI.xlua_tointeger(L, 2);
                    double _id = LuaAPI.lua_tonumber(L, 3);
                    int _buyCount = LuaAPI.xlua_tointeger(L, 4);
                    string _name = LuaAPI.lua_tostring(L, 5);
                    string _description = LuaAPI.lua_tostring(L, 6);
                    int _picture = LuaAPI.xlua_tointeger(L, 7);
                    int _quality = LuaAPI.xlua_tointeger(L, 8);

                    gen_to_be_invoked.AddShopRecord( _grid, _id, _buyCount, _name, _description, _picture, _quality );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndShopUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndShopUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_IsSoulShopReminderOpen(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.IsSoulShopReminderOpen(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetGameplayShopPending(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _op = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.SetGameplayShopPending( _op );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowGameplayShop(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _functionId = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.ShowGameplayShop( _functionId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginGameplayShopUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    int _refreshTimes = LuaAPI.xlua_tointeger(L, 3);
                    int _freeRefreshTimes = LuaAPI.xlua_tointeger(L, 4);
                    int _refreshRemainingSeconds = LuaAPI.xlua_tointeger(L, 5);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 6);

                    gen_to_be_invoked.BeginGameplayShopUpdate( _type, _refreshTimes, _freeRefreshTimes, _refreshRemainingSeconds, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddGameplayShopRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _grid = LuaAPI.xlua_tointeger(L, 2);
                    double _id = LuaAPI.lua_tonumber(L, 3);
                    int _buyCount = LuaAPI.xlua_tointeger(L, 4);
                    string _name = LuaAPI.lua_tostring(L, 5);
                    string _description = LuaAPI.lua_tostring(L, 6);
                    int _picture = LuaAPI.xlua_tointeger(L, 7);
                    int _quality = LuaAPI.xlua_tointeger(L, 8);

                    gen_to_be_invoked.AddGameplayShopRecord( _grid, _id, _buyCount, _name, _description, _picture, _quality );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndGameplayShopUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndGameplayShopUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ApplyGameplayShopPurchase(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _rawType = LuaAPI.xlua_tointeger(L, 2);
                    double _rawId = LuaAPI.lua_tonumber(L, 3);
                    int _buyCount = LuaAPI.xlua_tointeger(L, 4);
                    int _rewardType = LuaAPI.xlua_tointeger(L, 5);
                    double _rewardAmount = LuaAPI.lua_tonumber(L, 6);

                        var gen_ret = gen_to_be_invoked.ApplyGameplayShopPurchase( _rawType, _rawId, _buyCount, _rewardType, _rewardAmount );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetGameplayShopBuyCount(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _rawType = LuaAPI.xlua_tointeger(L, 2);
                    double _rawId = LuaAPI.lua_tonumber(L, 3);
                    int _buyCount = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.SetGameplayShopBuyCount( _rawType, _rawId, _buyCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearGameplayShopState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ClearGameplayShopState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowGameplayShopPurchaseReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _rawType = LuaAPI.xlua_tointeger(L, 2);
                    double _rawId = LuaAPI.lua_tonumber(L, 3);
                    int _rewardType = LuaAPI.xlua_tointeger(L, 4);
                    double _rewardAmount = LuaAPI.lua_tonumber(L, 5);
                    int _quantity = LuaAPI.xlua_tointeger(L, 6);

                    gen_to_be_invoked.ShowGameplayShopPurchaseReward( _rawType, _rawId, _rewardType, _rewardAmount, _quantity );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowGameplayShopItemDetail(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    ProjectX.Data.ShopRecord _item = (ProjectX.Data.ShopRecord)translator.GetObject(L, 2, typeof(ProjectX.Data.ShopRecord));

                    gen_to_be_invoked.ShowGameplayShopItemDetail( _item );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ApplyShopPurchase(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _rawId = LuaAPI.lua_tonumber(L, 2);
                    int _buyCount = LuaAPI.xlua_tointeger(L, 3);
                    int _rewardType = LuaAPI.xlua_tointeger(L, 4);
                    double _rewardAmount = LuaAPI.lua_tonumber(L, 5);

                        var gen_ret = gen_to_be_invoked.ApplyShopPurchase( _rawId, _buyCount, _rewardType, _rewardAmount );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetShopBuyCount(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _rawId = LuaAPI.lua_tonumber(L, 2);
                    int _buyCount = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.SetShopBuyCount( _rawId, _buyCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearShopState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ClearShopState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_RequestShopCount(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _rawId = LuaAPI.lua_tonumber(L, 2);

                    gen_to_be_invoked.RequestShopCount( _rawId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowShopPurchaseReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _rawId = LuaAPI.lua_tonumber(L, 2);
                    int _rewardType = LuaAPI.xlua_tointeger(L, 3);
                    double _rewardAmount = LuaAPI.lua_tonumber(L, 4);
                    int _quantity = LuaAPI.xlua_tointeger(L, 5);

                    gen_to_be_invoked.ShowShopPurchaseReward( _rawId, _rewardType, _rewardAmount, _quantity );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_IsSpiritActive(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.IsSpiritActive(  );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowStaminaClaim(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowStaminaClaim(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginStaminaClaimState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BeginStaminaClaimState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddStaminaClaimState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _index = LuaAPI.xlua_tointeger(L, 2);
                    int _state = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.AddStaminaClaimState( _index, _state );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CommitStaminaClaimState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CommitStaminaClaimState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginStaminaClaimRequest(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _index = LuaAPI.xlua_tointeger(L, 2);
                    int _paidType = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.BeginStaminaClaimRequest( _index, _paidType );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CompleteStaminaClaimRequest(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _index = LuaAPI.xlua_tointeger(L, 2);
                    int _paidType = LuaAPI.xlua_tointeger(L, 3);
                    bool _success = LuaAPI.lua_toboolean(L, 4);
                    double _stamina = LuaAPI.lua_tonumber(L, 5);
                    string _error = LuaAPI.lua_tostring(L, 6);

                    gen_to_be_invoked.CompleteStaminaClaimRequest( _index, _paidType, _success, _stamina, _error );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetTeamPeerRoleId(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetTeamPeerRoleId(  );
                        LuaAPI.xlua_pushuint(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetTeamLeaderId(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetTeamLeaderId(  );
                        LuaAPI.xlua_pushuint(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetTeamPlayerCount(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetTeamPlayerCount(  );
                        LuaAPI.xlua_pushinteger(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_TeamContainsPlayer(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _roleId = LuaAPI.lua_tonumber(L, 2);

                        var gen_ret = gen_to_be_invoked.TeamContainsPlayer( _roleId );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginTeamUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _teamType = LuaAPI.xlua_tointeger(L, 2);
                    int _formationId = LuaAPI.xlua_tointeger(L, 3);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.BeginTeamUpdate( _teamType, _formationId, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddTeamPlayerMember(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _sourcePosition = LuaAPI.xlua_tointeger(L, 2);
                    int _lineupPosition = LuaAPI.xlua_tointeger(L, 3);
                    bool _isLeader = LuaAPI.lua_toboolean(L, 4);
                    double _roleId = LuaAPI.lua_tonumber(L, 5);
                    string _name = LuaAPI.lua_tostring(L, 6);
                    int _level = LuaAPI.xlua_tointeger(L, 7);
                    int _sex = LuaAPI.xlua_tointeger(L, 8);
                    int _head = LuaAPI.xlua_tointeger(L, 9);
                    double _power = LuaAPI.lua_tonumber(L, 10);
                    bool _temporarilyAway = LuaAPI.lua_toboolean(L, 11);
                    double _serverZone = LuaAPI.lua_tonumber(L, 12);
                    double _serverId = LuaAPI.lua_tonumber(L, 13);
                    double _shapeId = LuaAPI.lua_tonumber(L, 14);

                    gen_to_be_invoked.AddTeamPlayerMember( _sourcePosition, _lineupPosition, _isLeader, _roleId, _name, _level, _sex, _head, _power, _temporarilyAway, _serverZone, _serverId, _shapeId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddTeamPetMember(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _sourcePosition = LuaAPI.xlua_tointeger(L, 2);
                    int _lineupPosition = LuaAPI.xlua_tointeger(L, 3);
                    double _petId = LuaAPI.lua_tonumber(L, 4);
                    string _name = LuaAPI.lua_tostring(L, 5);
                    int _level = LuaAPI.xlua_tointeger(L, 6);
                    int _star = LuaAPI.xlua_tointeger(L, 7);
                    int _breakLevel = LuaAPI.xlua_tointeger(L, 8);
                    double _power = LuaAPI.lua_tonumber(L, 9);

                    gen_to_be_invoked.AddTeamPetMember( _sourcePosition, _lineupPosition, _petId, _name, _level, _star, _breakLevel, _power );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndTeamUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndTeamUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_MarkTeamCreated(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.MarkTeamCreated(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ClearTeamState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ClearTeamState(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddTeamInvitation(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);
                    string _name = LuaAPI.lua_tostring(L, 3);
                    int _level = LuaAPI.xlua_tointeger(L, 4);
                    int _sex = LuaAPI.xlua_tointeger(L, 5);
                    int _head = LuaAPI.xlua_tointeger(L, 6);
                    double _power = LuaAPI.lua_tonumber(L, 7);

                    gen_to_be_invoked.AddTeamInvitation( _id, _name, _level, _sex, _head, _power );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_RemoveTeamInvitation(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);

                    gen_to_be_invoked.RemoveTeamInvitation( _id );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetTeamError(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _message = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.SetTeamError( _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginWelfareSignUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _signedToday = LuaAPI.lua_toboolean(L, 2);
                    int _signedDays = LuaAPI.xlua_tointeger(L, 3);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.BeginWelfareSignUpdate( _signedToday, _signedDays, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddWelfareSign(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _day = LuaAPI.xlua_tointeger(L, 2);
                    int _rewardType = LuaAPI.xlua_tointeger(L, 3);
                    double _rewardId = LuaAPI.lua_tonumber(L, 4);
                    double _amount = LuaAPI.lua_tonumber(L, 5);
                    double _rewardValue = LuaAPI.lua_tonumber(L, 6);
                    int _vipLevel = LuaAPI.xlua_tointeger(L, 7);
                    int _vipMultiple = LuaAPI.xlua_tointeger(L, 8);
                    string _name = LuaAPI.lua_tostring(L, 9);
                    int _picture = LuaAPI.xlua_tointeger(L, 10);
                    int _quality = LuaAPI.xlua_tointeger(L, 11);

                    gen_to_be_invoked.AddWelfareSign( _day, _rewardType, _rewardId, _amount, _rewardValue, _vipLevel, _vipMultiple, _name, _picture, _quality );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndWelfareSignUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndWelfareSignUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginWelfareOnlineUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _claimedCount = LuaAPI.xlua_tointeger(L, 2);
                    double _accumulatedSeconds = LuaAPI.lua_tonumber(L, 3);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.BeginWelfareOnlineUpdate( _claimedCount, _accumulatedSeconds, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddWelfareOnline(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    int _cumulativeMinutes = LuaAPI.xlua_tointeger(L, 3);
                    double _requiredSeconds = LuaAPI.lua_tonumber(L, 4);
                    int _rewardType = LuaAPI.xlua_tointeger(L, 5);
                    double _rewardId = LuaAPI.lua_tonumber(L, 6);
                    double _amount = LuaAPI.lua_tonumber(L, 7);
                    string _name = LuaAPI.lua_tostring(L, 8);
                    int _picture = LuaAPI.xlua_tointeger(L, 9);
                    int _quality = LuaAPI.xlua_tointeger(L, 10);

                    gen_to_be_invoked.AddWelfareOnline( _id, _cumulativeMinutes, _requiredSeconds, _rewardType, _rewardId, _amount, _name, _picture, _quality );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndWelfareOnlineUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndWelfareOnlineUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetWelfareError(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _message = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.SetWelfareError( _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CaptureWelfareAndClaim(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CaptureWelfareAndClaim(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginWorldChapterList(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _mapType = LuaAPI.xlua_tointeger(L, 2);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 3);

                    gen_to_be_invoked.BeginWorldChapterList( _mapType, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddWorldChapter(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);
                    string _name = LuaAPI.lua_tostring(L, 3);
                    int _openLevel = LuaAPI.xlua_tointeger(L, 4);
                    int _maximumStars = LuaAPI.xlua_tointeger(L, 5);

                    gen_to_be_invoked.AddWorldChapter( _id, _name, _openLevel, _maximumStars );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetWorldChapterProgress(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);
                    int _ownedStars = LuaAPI.xlua_tointeger(L, 3);
                    int _claimedBoxes = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.SetWorldChapterProgress( _id, _ownedStars, _claimedBoxes );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndWorldChapterList(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);


			    int gen_param_count = LuaAPI.lua_gettop(L);

                if(gen_param_count == 4&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 2)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 3)&& LuaTypes.LUA_TBOOLEAN == LuaAPI.lua_type(L, 4))
                {
                    double _currentChapterId = LuaAPI.lua_tonumber(L, 2);
                    double _currentStageId = LuaAPI.lua_tonumber(L, 3);
                    bool _snapshotOnly = LuaAPI.lua_toboolean(L, 4);

                    gen_to_be_invoked.EndWorldChapterList( _currentChapterId, _currentStageId, _snapshotOnly );



                    return 0;
                }
                if(gen_param_count == 3&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 2)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 3))
                {
                    double _currentChapterId = LuaAPI.lua_tonumber(L, 2);
                    double _currentStageId = LuaAPI.lua_tonumber(L, 3);

                    gen_to_be_invoked.EndWorldChapterList( _currentChapterId, _currentStageId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

            return LuaAPI.luaL_error(L, "invalid arguments to ProjectX.Core.ProjectXApp.EndWorldChapterList!");

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetFirstWorldChapterId(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetFirstWorldChapterId(  );
                        LuaAPI.lua_pushnumber(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetWorldSelectedChapterId(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetWorldSelectedChapterId(  );
                        LuaAPI.lua_pushnumber(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetWorldPreferredStageId(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetWorldPreferredStageId(  );
                        LuaAPI.lua_pushnumber(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetWorldSelectedStageId(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetWorldSelectedStageId(  );
                        LuaAPI.lua_pushnumber(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginWorldStageList(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _mapType = LuaAPI.xlua_tointeger(L, 2);
                    double _chapterId = LuaAPI.lua_tonumber(L, 3);
                    string _chapterName = LuaAPI.lua_tostring(L, 4);
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 5);

                    gen_to_be_invoked.BeginWorldStageList( _mapType, _chapterId, _chapterName, _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginWorldStage(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _id = LuaAPI.lua_tonumber(L, 2);
                    string _name = LuaAPI.lua_tostring(L, 3);
                    int _stars = LuaAPI.xlua_tointeger(L, 4);
                    int _attempts = LuaAPI.xlua_tointeger(L, 5);
                    int _spiritCost = LuaAPI.xlua_tointeger(L, 6);
                    int _remainingResets = LuaAPI.xlua_tointeger(L, 7);
                    int _resetCost = LuaAPI.xlua_tointeger(L, 8);
                    double _nextStageId = LuaAPI.lua_tonumber(L, 9);
                    double _rewardBoxId = LuaAPI.lua_tonumber(L, 10);
                    int _rewardBoxState = LuaAPI.xlua_tointeger(L, 11);

                    gen_to_be_invoked.BeginWorldStage( _id, _name, _stars, _attempts, _spiritCost, _remainingResets, _resetCost, _nextStageId, _rewardBoxId, _rewardBoxState );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddWorldStageReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    double _id = LuaAPI.lua_tonumber(L, 3);
                    double _amount = LuaAPI.lua_tonumber(L, 4);
                    string _name = LuaAPI.lua_tostring(L, 5);
                    int _picture = LuaAPI.xlua_tointeger(L, 6);
                    int _quality = LuaAPI.xlua_tointeger(L, 7);
                    bool _isCurrency = LuaAPI.lua_toboolean(L, 8);

                    gen_to_be_invoked.AddWorldStageReward( _type, _id, _amount, _name, _picture, _quality, _isCurrency );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndWorldStage(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndWorldStage(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetWorldBossReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _rewardId = LuaAPI.lua_tonumber(L, 2);

                    gen_to_be_invoked.SetWorldBossReward( _rewardId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddWorldStarBox(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _requiredStars = LuaAPI.xlua_tointeger(L, 2);
                    double _rewardId = LuaAPI.lua_tonumber(L, 3);
                    int _state = LuaAPI.xlua_tointeger(L, 4);

                    gen_to_be_invoked.AddWorldStarBox( _requiredStars, _rewardId, _state );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndWorldStageList(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);


			    int gen_param_count = LuaAPI.lua_gettop(L);

                if(gen_param_count == 2&& LuaTypes.LUA_TBOOLEAN == LuaAPI.lua_type(L, 2))
                {
                    bool _snapshotOnly = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.EndWorldStageList( _snapshotOnly );



                    return 0;
                }
                if(gen_param_count == 1)
                {

                    gen_to_be_invoked.EndWorldStageList(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

            return LuaAPI.luaL_error(L, "invalid arguments to ProjectX.Core.ProjectXApp.EndWorldStageList!");

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetWorldStageStatus(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _mapType = LuaAPI.xlua_tointeger(L, 2);
                    double _chapterId = LuaAPI.lua_tonumber(L, 3);
                    double _stageId = LuaAPI.lua_tonumber(L, 4);
                    int _stars = LuaAPI.xlua_tointeger(L, 5);
                    int _foughtCount = LuaAPI.xlua_tointeger(L, 6);
                    int _remainingResets = LuaAPI.xlua_tointeger(L, 7);

                    gen_to_be_invoked.SetWorldStageStatus( _mapType, _chapterId, _stageId, _stars, _foughtCount, _remainingResets );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ApplyWorldBattleResult(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);


			    int gen_param_count = LuaAPI.lua_gettop(L);

                if(gen_param_count == 11&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 2)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 3)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 4)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 5)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 6)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 7)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 8)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 9)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 10)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 11))
                {
                    int _foughtCount = LuaAPI.xlua_tointeger(L, 2);
                    double _foughtStageId = LuaAPI.lua_tonumber(L, 3);
                    double _unlockedChapterId = LuaAPI.lua_tonumber(L, 4);
                    double _unlockedStageId = LuaAPI.lua_tonumber(L, 5);
                    double _unlockedBoxId = LuaAPI.lua_tonumber(L, 6);
                    double _unlockedStarBoxId = LuaAPI.lua_tonumber(L, 7);
                    int _stars = LuaAPI.xlua_tointeger(L, 8);
                    int _chainIndex = LuaAPI.xlua_tointeger(L, 9);
                    int _chainTotal = LuaAPI.xlua_tointeger(L, 10);
                    double _chainNextStageId = LuaAPI.lua_tonumber(L, 11);

                    gen_to_be_invoked.ApplyWorldBattleResult( _foughtCount, _foughtStageId, _unlockedChapterId, _unlockedStageId, _unlockedBoxId, _unlockedStarBoxId, _stars, _chainIndex, _chainTotal, _chainNextStageId );



                    return 0;
                }
                if(gen_param_count == 10&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 2)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 3)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 4)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 5)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 6)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 7)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 8)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 9)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 10))
                {
                    int _foughtCount = LuaAPI.xlua_tointeger(L, 2);
                    double _foughtStageId = LuaAPI.lua_tonumber(L, 3);
                    double _unlockedChapterId = LuaAPI.lua_tonumber(L, 4);
                    double _unlockedStageId = LuaAPI.lua_tonumber(L, 5);
                    double _unlockedBoxId = LuaAPI.lua_tonumber(L, 6);
                    double _unlockedStarBoxId = LuaAPI.lua_tonumber(L, 7);
                    int _stars = LuaAPI.xlua_tointeger(L, 8);
                    int _chainIndex = LuaAPI.xlua_tointeger(L, 9);
                    int _chainTotal = LuaAPI.xlua_tointeger(L, 10);

                    gen_to_be_invoked.ApplyWorldBattleResult( _foughtCount, _foughtStageId, _unlockedChapterId, _unlockedStageId, _unlockedBoxId, _unlockedStarBoxId, _stars, _chainIndex, _chainTotal );



                    return 0;
                }
                if(gen_param_count == 9&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 2)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 3)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 4)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 5)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 6)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 7)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 8)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 9))
                {
                    int _foughtCount = LuaAPI.xlua_tointeger(L, 2);
                    double _foughtStageId = LuaAPI.lua_tonumber(L, 3);
                    double _unlockedChapterId = LuaAPI.lua_tonumber(L, 4);
                    double _unlockedStageId = LuaAPI.lua_tonumber(L, 5);
                    double _unlockedBoxId = LuaAPI.lua_tonumber(L, 6);
                    double _unlockedStarBoxId = LuaAPI.lua_tonumber(L, 7);
                    int _stars = LuaAPI.xlua_tointeger(L, 8);
                    int _chainIndex = LuaAPI.xlua_tointeger(L, 9);

                    gen_to_be_invoked.ApplyWorldBattleResult( _foughtCount, _foughtStageId, _unlockedChapterId, _unlockedStageId, _unlockedBoxId, _unlockedStarBoxId, _stars, _chainIndex );



                    return 0;
                }
                if(gen_param_count == 8&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 2)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 3)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 4)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 5)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 6)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 7)&& LuaTypes.LUA_TNUMBER == LuaAPI.lua_type(L, 8))
                {
                    int _foughtCount = LuaAPI.xlua_tointeger(L, 2);
                    double _foughtStageId = LuaAPI.lua_tonumber(L, 3);
                    double _unlockedChapterId = LuaAPI.lua_tonumber(L, 4);
                    double _unlockedStageId = LuaAPI.lua_tonumber(L, 5);
                    double _unlockedBoxId = LuaAPI.lua_tonumber(L, 6);
                    double _unlockedStarBoxId = LuaAPI.lua_tonumber(L, 7);
                    int _stars = LuaAPI.xlua_tointeger(L, 8);

                    gen_to_be_invoked.ApplyWorldBattleResult( _foughtCount, _foughtStageId, _unlockedChapterId, _unlockedStageId, _unlockedBoxId, _unlockedStarBoxId, _stars );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

            return LuaAPI.luaL_error(L, "invalid arguments to ProjectX.Core.ProjectXApp.ApplyWorldBattleResult!");

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ApplyWorldChainLose(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _nextStageId = LuaAPI.lua_tonumber(L, 2);

                    gen_to_be_invoked.ApplyWorldChainLose( _nextStageId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetWorldChainAuto(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _enabled = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.SetWorldChainAuto( _enabled );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetWorldChainAutoNext(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _enabled = LuaAPI.lua_toboolean(L, 2);

                    gen_to_be_invoked.SetWorldChainAutoNext( _enabled );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ContinueWorldChain(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _nextStageId = LuaAPI.lua_tonumber(L, 2);

                    gen_to_be_invoked.ContinueWorldChain( _nextStageId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_CancelWorldChain(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.CancelWorldChain(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowWorldBattleResult(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _stars = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.ShowWorldBattleResult( _stars );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ApplyWorldBoxClaim(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _chapterId = LuaAPI.lua_tonumber(L, 2);
                    double _boxId = LuaAPI.lua_tonumber(L, 3);

                    gen_to_be_invoked.ApplyWorldBoxClaim( _chapterId, _boxId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetWorldError(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _message = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.SetWorldError( _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetWorldAchievementPending(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _index = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.SetWorldAchievementPending( _index );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetWorldBoxPending(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _chapterId = LuaAPI.lua_tonumber(L, 2);
                    double _boxId = LuaAPI.lua_tonumber(L, 3);

                    gen_to_be_invoked.SetWorldBoxPending( _chapterId, _boxId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetWorldBoxSnapshotChapterIds(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetWorldBoxSnapshotChapterIds(  );
                        translator.Push(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowFengShenStoryBattleResult(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _stars = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.ShowFengShenStoryBattleResult( _stars );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_StopExpedition(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _reason = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.StopExpedition( _reason );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_GetWorldBoxChapterId(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                        var gen_ret = gen_to_be_invoked.GetWorldBoxChapterId(  );
                        LuaAPI.xlua_pushuint(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_DescribeWorldReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    double _id = LuaAPI.lua_tonumber(L, 3);
                    double _amount = LuaAPI.lua_tonumber(L, 4);

                        var gen_ret = gen_to_be_invoked.DescribeWorldReward( _type, _id, _amount );
                        translator.Push(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddWorldRewardRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    double _id = LuaAPI.lua_tonumber(L, 3);
                    double _amount = LuaAPI.lua_tonumber(L, 4);
                    string _name = LuaAPI.lua_tostring(L, 5);
                    int _picture = LuaAPI.xlua_tointeger(L, 6);
                    int _quality = LuaAPI.xlua_tointeger(L, 7);

                    gen_to_be_invoked.AddWorldRewardRecord( _type, _id, _amount, _name, _picture, _quality );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetWorldAchievementState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _type = LuaAPI.lua_tonumber(L, 2);
                    double _bitmap = LuaAPI.lua_tonumber(L, 3);

                    gen_to_be_invoked.SetWorldAchievementState( _type, _bitmap );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ApplyWorldAchievementClaim(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    double _index = LuaAPI.lua_tonumber(L, 2);
                    double _type = LuaAPI.lua_tonumber(L, 3);
                    double _bitmap = LuaAPI.lua_tonumber(L, 4);
                    double _rewardType = LuaAPI.lua_tonumber(L, 5);
                    double _amount = LuaAPI.lua_tonumber(L, 6);

                    gen_to_be_invoked.ApplyWorldAchievementClaim( _index, _type, _bitmap, _rewardType, _amount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowXunBao(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowXunBao(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetXunBaoState(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _remaining = LuaAPI.xlua_tointeger(L, 2);
                    double _recoverySeconds = LuaAPI.lua_tonumber(L, 3);

                    gen_to_be_invoked.SetXunBaoState( _remaining, _recoverySeconds );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginXunBaoOperation(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _operation = LuaAPI.xlua_tointeger(L, 2);
                    int _faBaoId = LuaAPI.xlua_tointeger(L, 3);

                        var gen_ret = gen_to_be_invoked.BeginXunBaoOperation( _operation, _faBaoId );
                        LuaAPI.lua_pushboolean(L, gen_ret);



                    return 1;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetXunBaoOperationResult(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    bool _succeeded = LuaAPI.lua_toboolean(L, 2);
                    string _message = LuaAPI.lua_tostring(L, 3);
                    double _remaining = LuaAPI.lua_tonumber(L, 4);
                    double _recoverySeconds = LuaAPI.lua_tonumber(L, 5);

                    gen_to_be_invoked.SetXunBaoOperationResult( _succeeded, _message, _remaining, _recoverySeconds );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_PlayXunBaoComposeFeedback(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.PlayXunBaoComposeFeedback(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginXunBaoRewardUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BeginXunBaoRewardUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginXunBaoRewardBatch(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.BeginXunBaoRewardBatch(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddXunBaoReward(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _type = LuaAPI.xlua_tointeger(L, 2);
                    double _id = LuaAPI.lua_tonumber(L, 3);
                    double _amount = LuaAPI.lua_tonumber(L, 4);

                    gen_to_be_invoked.AddXunBaoReward( _type, _id, _amount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndXunBaoRewardBatch(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndXunBaoRewardBatch(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndXunBaoRewardUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _searchCount = LuaAPI.xlua_tointeger(L, 2);
                    int _resultMode = LuaAPI.xlua_tointeger(L, 3);
                    double _faBaoId = LuaAPI.lua_tonumber(L, 4);
                    double _suiId = LuaAPI.lua_tonumber(L, 5);

                    gen_to_be_invoked.EndXunBaoRewardUpdate( _searchCount, _resultMode, _faBaoId, _suiId );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_OpenXunBaoSearchTokenBag(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.OpenXunBaoSearchTokenBag(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_ShowYouLi(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.ShowYouLi(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_BeginYouLiUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _expectedCount = LuaAPI.xlua_tointeger(L, 2);

                    gen_to_be_invoked.BeginYouLiUpdate( _expectedCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_AddYouLiRecord(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    int _id = LuaAPI.xlua_tointeger(L, 2);
                    int _mode = LuaAPI.xlua_tointeger(L, 3);
                    int _durationType = LuaAPI.xlua_tointeger(L, 4);
                    int _heroId = LuaAPI.xlua_tointeger(L, 5);
                    double _lastTime = LuaAPI.lua_tonumber(L, 6);
                    double _endTime = LuaAPI.lua_tonumber(L, 7);
                    int _fragments = LuaAPI.xlua_tointeger(L, 8);
                    int _rewardBatchCount = LuaAPI.xlua_tointeger(L, 9);
                    int _dialogueCount = LuaAPI.xlua_tointeger(L, 10);

                    gen_to_be_invoked.AddYouLiRecord( _id, _mode, _durationType, _heroId, _lastTime, _endTime, _fragments, _rewardBatchCount, _dialogueCount );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_EndYouLiUpdate(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {

                    gen_to_be_invoked.EndYouLiUpdate(  );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _m_SetYouLiError(RealStatePtr L)
        {
		    try {

                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);


                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);



                {
                    string _message = LuaAPI.lua_tostring(L, 2);

                    gen_to_be_invoked.SetYouLiError( _message );



                    return 0;
                }

            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }

        }




        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsBagInputOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsBagInputOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsBagGiftOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsBagGiftOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsBagSourceOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsBagSourceOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsBagEquipmentInfoOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsBagEquipmentInfoOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_BagModalQuantity(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.BagModalQuantity);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_BagModalDisplayText(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushstring(L, gen_to_be_invoked.BagModalDisplayText);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_BagChoiceCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.BagChoiceCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_BagHasChoice(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.BagHasChoice);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Instance(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
			    translator.Push(L, ProjectX.Core.ProjectXApp.Instance);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_Status(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushstring(L, gen_to_be_invoked.Status);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_CompletionStatus(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushstring(L, gen_to_be_invoked.CompletionStatus);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_NetworkState(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                translator.Push(L, gen_to_be_invoked.NetworkState);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsBagOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsBagOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_BagMissingIconCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.BagMissingIconCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsSettingsOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsSettingsOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsSettingsDataReady(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsSettingsDataReady);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsLoginVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsLoginVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_LoginPlayingAnimationCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.LoginPlayingAnimationCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsRoleCreateVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsRoleCreateVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsGameNoticeOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsGameNoticeOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_GameNoticeCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.GameNoticeCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_GameNoticeRequested(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.GameNoticeRequested);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsTaskOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsTaskOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsGuildOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsGuildOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsWorldOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsWorldOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsWelfareOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsWelfareOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_WorldChapterCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.WorldChapterCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_WorldStageCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.WorldStageCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_WelfareSignCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.WelfareSignCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_WelfareOnlineCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.WelfareOnlineCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_WelfareMissingIconCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.WelfareMissingIconCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsWelfareHotPointVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsWelfareHotPointVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsActivityOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsActivityOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_ActivityCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.ActivityCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_ActivityRewardCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.ActivityRewardCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsActivityEmptyVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsActivityEmptyVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsActivityDailyRechargeVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsActivityDailyRechargeVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsActivityHotPointVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsActivityHotPointVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsDrawOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsDrawOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_DrawPoolCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.DrawPoolCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_DrawResultCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.DrawResultCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsDrawResultVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsDrawResultVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsDrawEffectLoaded(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsDrawEffectLoaded);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsGameplayOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsGameplayOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_GameplayRenderedCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.GameplayRenderedCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_GameplayMissingIconCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.GameplayMissingIconCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsGameplayEmptyVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsGameplayEmptyVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_GameplayEnterButtonCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.GameplayEnterButtonCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsYouLiOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsYouLiOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_YouLiRenderedCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.YouLiRenderedCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsYouLiEmptyVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsYouLiEmptyVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsFengShenStoryOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsFengShenStoryOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsFengShenStoryAuthoritativeVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsFengShenStoryAuthoritativeVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsArenaOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsArenaOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsArenaAuthoritativeVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsArenaAuthoritativeVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsKunLunOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsKunLunOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsKunLunAuthoritativeVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsKunLunAuthoritativeVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsBloodFightOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsBloodFightOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsBloodFightAuthoritativeVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsBloodFightAuthoritativeVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsXunBaoOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsXunBaoOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsXunBaoAuthoritativeVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsXunBaoAuthoritativeVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsSevenDayOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsSevenDayOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsSevenDayAuthoritativeVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsSevenDayAuthoritativeVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsStaminaClaimOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsStaminaClaimOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsStaminaClaimAuthoritativeVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsStaminaClaimAuthoritativeVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsResourceRecoveryOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsResourceRecoveryOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsResourceRecoveryAuthoritativeVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsResourceRecoveryAuthoritativeVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsFundsOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsFundsOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsFundsAuthoritativeVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsFundsAuthoritativeVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsGameplayShopOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsGameplayShopOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_GameplayShopRenderedCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.GameplayShopRenderedCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_GameplayShopMissingIconCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.GameplayShopMissingIconCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_TaskCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.TaskCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsTaskHotPointVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsTaskHotPointVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsRewardVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsRewardVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_RewardCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.RewardCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsHeroOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsHeroOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsHeroEquipmentOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsHeroEquipmentOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_HeroEquipmentCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.HeroEquipmentCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_FaBaoCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.FaBaoCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_HeroEquipmentMissingIconCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.HeroEquipmentMissingIconCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_HeroCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.HeroCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsErrorVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsErrorVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsLoadingVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsLoadingVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsToastVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsToastVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsServerTimeSynchronized(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsServerTimeSynchronized);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsMailOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsMailOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_MailCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.MailCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_MailMissingIconCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.MailMissingIconCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsMailRedDotVisible(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsMailRedDotVisible);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsShopOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsShopOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_ShopCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.ShopCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_ShopMissingIconCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.ShopMissingIconCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsFriendOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsFriendOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_FriendCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.FriendCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_FriendApplicationCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.FriendApplicationCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_FriendRenderedCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.FriendRenderedCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsChatOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsChatOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_ChatCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.ChatCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_ChatRenderedCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.ChatRenderedCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsTeamOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsTeamOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_TeamPlayerCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.TeamPlayerCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_TeamRenderedPlayerCount(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.TeamRenderedPlayerCount);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_CurrentAppState(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                translator.Push(L, gen_to_be_invoked.CurrentAppState);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_HeroEquipmentStageChecksReady(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.HeroEquipmentStageChecksReady);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsDongFuOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsDongFuOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsFishOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsFishOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsGardenOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsGardenOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsJingJieOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsJingJieOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsJingJiePreviewOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsJingJiePreviewOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsJingJieBagSurfaceActive(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsJingJieBagSurfaceActive);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_JingJieCurrentId(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.JingJieCurrentId);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsLibraryOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsLibraryOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsFormationPopupOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsFormationPopupOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsSpiritOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsSpiritOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_CurrentStoryStep(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.xlua_pushinteger(L, gen_to_be_invoked.CurrentStoryStep);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }

        [MonoPInvokeCallbackAttribute(typeof(LuaCSFunction))]
        static int _g_get_IsStoryDialogueOpen(RealStatePtr L)
        {
		    try {
                ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);

                ProjectX.Core.ProjectXApp gen_to_be_invoked = (ProjectX.Core.ProjectXApp)translator.FastGetCSObj(L, 1);
                LuaAPI.lua_pushboolean(L, gen_to_be_invoked.IsStoryDialogueOpen);
            } catch(System.Exception gen_e) {
                return LuaAPI.luaL_error(L, "c# exception:" + gen_e);
            }
            return 1;
        }







    }
}
