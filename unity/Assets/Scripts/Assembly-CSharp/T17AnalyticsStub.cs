namespace T17.Analytics
{
    public static class DeviceInfo
    {
        public enum PlatformEnum
        {
            NOT_SET,
            STEAM,
            IOS
        }
    }

    public class Helper
    {
        public Helper(string serverUrl, string gameKey, string secretKey, DeviceInfo.PlatformEnum platformEnum, string userId, string buildVersion) { }
        public void EnableAnalytics(bool enable) { }
        public void AddDesignEvent(string eventName, object value = null) { }
        public void AddDesignEvent(string eventName, float? value) { }
    }
}
