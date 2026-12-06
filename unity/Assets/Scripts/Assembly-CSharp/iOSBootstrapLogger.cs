using System;
using System.IO;
using UnityEngine;

public static class iOSBootstrapLogger
{
    private static StreamWriter s_writer;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Init()
    {
        try
        {
            Application.targetFrameRate = 60;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;

            string logPath = Path.Combine(Application.persistentDataPath, "oc2ios.log");
            s_writer = new StreamWriter(logPath, false);
            s_writer.AutoFlush = true;
            s_writer.WriteLine("=== Overcooked! 2 iOS Boot: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + " ===");
            s_writer.WriteLine("Device: " + SystemInfo.deviceModel + " | OS: " + SystemInfo.operatingSystem);
            s_writer.WriteLine("GPU: " + SystemInfo.graphicsDeviceName + " (" + SystemInfo.graphicsDeviceType + ") | RAM: " + SystemInfo.systemMemorySize + " MB");
            s_writer.WriteLine("PersistentDataPath: " + Application.persistentDataPath);

            Application.logMessageReceived += OnLog;
        }
        catch (Exception)
        {
        }
    }

    private static void OnLog(string condition, string stackTrace, LogType type)
    {
        if (s_writer == null) return;
        try
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert || type == LogType.Warning)
            {
                s_writer.WriteLine("[" + type + "] " + condition);
                if (!string.IsNullOrEmpty(stackTrace))
                {
                    s_writer.WriteLine(stackTrace);
                }
            }
            else if (condition.Contains("[AssetBundleManager]") || condition.Contains("Loading "))
            {
                s_writer.WriteLine("[Log] " + condition);
            }
        }
        catch (Exception)
        {
        }
    }
}
