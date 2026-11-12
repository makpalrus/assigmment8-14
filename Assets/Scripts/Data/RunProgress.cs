using UnityEngine;

public static class RunProgress
{
    public static int SelectedLevel = 1;
    public static bool NewRecord, FullRun, RunActive;
    static int completedInRun;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        SelectedLevel = 1;
        ResetRun();
        RunActive = false;
    }

    static void ResetRun()
    {
        completedInRun = 0;
        NewRecord = false;
        FullRun = false;
        GameTimer.TotalTime = 0f;
    }

    public static void StartRun() { StartLevel(1); }

    public static void StartLevel(int number)
    {
        if (!SaveManager.Instance.Data.unlockedLevels.Contains(number)) return;
        ResetRun();
        RunActive = true;
        LevelLoader.Open(number);
    }

    public static bool CompleteLevel(LevelData level)
    {
        if (!RunActive) return false;
        if (level.number == completedInRun + 1) completedInRun++;
        SaveManager.Instance.LevelCompleted(level);
        if (level.nextLevel > 0)
        {
            LevelLoader.Open(level.nextLevel);
            return false;
        }
        RunActive = false;
        FullRun = completedInRun == 3;
        if (FullRun) NewRecord = SaveManager.Instance.FinishRun(GameTimer.TotalTime);
        return true;
    }

    public static void EndRun() { RunActive = false; }
}
