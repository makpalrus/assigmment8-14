using UnityEngine;

[DefaultExecutionOrder(-100)]
public class GameTimer : MonoBehaviour
{
    public bool IsRunning;
    public static float TotalTime;
    public float LevelTime { get; private set; }

    void Update()
    {
        if (!IsRunning) return;
        LevelTime += Time.deltaTime;
        TotalTime += Time.deltaTime;
    }

    public bool TimeIsUp(float limit)
    {
        if (limit <= 0f) return false;
        return LevelTime >= limit;
    }

    public static string FormatTime(float time)
    {
        if (time <= 0f) return "--:--.--";
        int minutes = (int)(time / 60f);
        int seconds = (int)(time % 60f);
        int hundredths = (int)((time % 1f) * 100f);
        return minutes.ToString("00") + ":" + seconds.ToString("00") + "." + hundredths.ToString("00");
    }
}
