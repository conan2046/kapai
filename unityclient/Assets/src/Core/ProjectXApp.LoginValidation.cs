using System;
using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private void InvokeLoginForValidation() =>
            Fail("固定账号自动登录已停用，请使用隔离存档。");

        public bool ValidateLoginUi(out string detail)
        {
            if (!IsLoginVisible || loginPresenter == null || !loginPresenter.HasSinglePlayerControls)
            { detail = "Single-player title is missing"; return false; }
            foreach (string key in new[] { LoginButtonPath, LoginServerButtonPath, "Layer/Login/Btn_Login" })
                if (loginView.FindNode(key)?.activeInHierarchy == true)
                { detail = "Unexpected login entry " + key; return false; }
            if (startupPresenter != null)
            { detail = "Unexpected slot preparation at the title screen"; return false; }
            Image logo = loginBackgroundView?.FindNode("UI_Login/Image_1")?.GetComponent<Image>();
            if (logo == null || !logo.isActiveAndEnabled || logo.overrideSprite == null)
            { detail = "Title logo is missing"; return false; }
            detail = "Single-player title ready: " + logo.overrideSprite.name;
            return true;
        }

        public bool ValidateRoleCreateUi(out string detail)
        {
            if (loginPresenter == null) { detail = "LoginPresenter is missing"; return false; }
            return loginPresenter.ValidateRoleAnimations(out detail);
        }

        private void InvokeRoleCreateForValidation()
        {
            try { loginPresenter?.InvokeRoleCreate(); }
            catch (Exception exception) { Fail(exception.Message); }
        }

        public void CompleteLoginValidation(bool createdRole)
        {
            if (!HasCommandLineFlag("-projectXLoginValidation")) return;
            bool requireNoticeResponse = HasCommandLineFlag("-projectXRequireNoticeResponse");
            bool validRoot = mainView != null && (services?.UiStack.Current == mainView
                || (requireNoticeResponse && services?.UiStack.Current == noticeView));
            if (!validRoot)
            { Fail("Login validation reached completion without the current UImainLayer/NoticeLayer stack."); return; }
            if (GetPlayerRoleId() == 0)
            { Fail("Login validation reached main UI with roleId=0."); return; }
            if (!gameNoticeRequested)
            { Fail("Login validation reached main UI without sending optional PRO_GONGGAO/88."); return; }
            if (requireNoticeResponse && (!IsGameNoticeOpen || GameNoticeCount <= 0))
            { Fail("Required local_test PRO_GONGGAO/88 response did not render NoticeLayer."); return; }
            if (services.Options.LoginClosureValidation)
            {
                SetStatus($"Login closure main ready: user={GetLocalUserId()} role={GetPlayerRoleId()} created={createdRole}.");
                return;
            }
            Complete($"COMPLETE: Single-player slot -> "
                + (createdRole ? "RoleCreateLayer + Create_5/Create_4 -> /1003 -> " : string.Empty)
                + $"/1004 -> current UImainLayer -> /88 NoticeLayer count={GameNoticeCount}; user={GetLocalUserId()} role={GetPlayerRoleId()}");
        }

        private void BeginLoginClosureValidation()
        {
            if (services.Options.LoginClosureValidation)
                Fail("固定账号登录测试已停用，请使用单机存档测试。");
        }
#endif
    }
}
