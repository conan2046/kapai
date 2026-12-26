namespace ProjectX.Core
{
    public sealed class AppConfig
    {
        public uint LocalUserId { get; set; } = 1;

        public static AppConfig LocalTest(AppLaunchOptions options = null)
        {
            options = options ?? AppLaunchOptions.Current();
            return new AppConfig { LocalUserId = options.LocalUserId };
        }
    }
}
