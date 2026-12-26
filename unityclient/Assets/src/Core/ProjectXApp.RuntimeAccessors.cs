namespace ProjectX.Core
{
    public sealed partial class ProjectXApp
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        public bool IsAutomation() => services?.Options.Automation ?? false;
#else
        public bool IsAutomation() => false;
#endif
        public bool HasCommandLineFlag(string flag) => services?.Options.HasFlag(flag) ?? false;
        public uint GetLocalUserId() => services?.Config.LocalUserId ?? 1;
        public string GetRoleName() => loginPresenter?.RoleName ?? string.Empty;
        public int GetRoleSex() => loginPresenter?.SelectedSex ?? 1;
        public uint GetPlayerRoleId() => services?.Player.RoleId ?? 0;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        private uint GetValidationRoleId() => GetPlayerRoleId() != 0 ? GetPlayerRoleId() : validationRoleIdSnapshot;
#endif
        public bool IsFormationPopupOpen => formationPopupView?.GameObject.activeSelf == true;
    }
}
