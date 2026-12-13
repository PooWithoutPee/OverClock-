using UnityEngine;
using UnityEngine.SceneManagement;

// Static so the result of the last run survives scene loads.
public static class GameSession
{
    public const string TitleScene = "Title";
    public const string BattleScene = "SampleScene";
    public const string GameOverScene = "Dead";
    public const string VictoryScene = "Victory";

    public static bool LastRunWon { get; private set; }
    public static string LastRunReachedText { get; set; } = "";

    public static void StartRun()
    {
        LastRunWon = false;
        LastRunReachedText = "";
        SceneManager.LoadScene(BattleScene);
    }

    public static void EndRun(bool won)
    {
        LastRunWon = won;
        if (!won)
        {
            SceneManager.LoadScene(GameOverScene);
            return;
        }

        if (Application.CanStreamedLevelBeLoaded(VictoryScene))
        {
            SceneManager.LoadScene(VictoryScene);
        }
        else
        {
            Debug.LogWarning("[Victory] 'Victory' scene isn't in Build Settings, showing the overlay instead. Run Tools > Overclock > Create Victory Scene.");
            VictoryScreen.Show();
        }
    }

    public static void GoToTitle() => SceneManager.LoadScene(TitleScene);
}
