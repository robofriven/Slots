
public static class Logger
{
    // Toggle this from anywhere (even via inspector if you want)
    public static bool Enabled = true;

    [System.Diagnostics.Conditional("LOGS_ENABLED")]
    public static void Log(object msg)
    {
        if (!Enabled) return;
        UnityEngine.Debug.Log(msg);
    }

    [System.Diagnostics.Conditional("LOGS_ENABLED")]
    public static void Warn(object msg)
    {
        if (!Enabled) return;
        UnityEngine.Debug.LogWarning(msg);
    }

    [System.Diagnostics.Conditional("LOGS_ENABLED")]
    public static void Error(object msg)
    {
        if (!Enabled) return;
        UnityEngine.Debug.LogError(msg);
    }
    
    [System.Diagnostics.Conditional("LOGS_ENABLED")]
    public static void LogList<T>(System.Collections.Generic.IEnumerable<T> list)
    {
        if (!Enabled) return;
        foreach (var item in list)
        {
            UnityEngine.Debug.Log(item);
        }
    }
}
