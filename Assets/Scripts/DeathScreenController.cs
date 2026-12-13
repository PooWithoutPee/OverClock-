using UnityEngine;

public class DeathScreenController : Singleton<DeathScreenController>
{
    public void ShowDeathScreen() => GameSession.EndRun(won: false);

    public void ShowVictoryScreen() => GameSession.EndRun(won: true);

    public void RestartGame() => GameSession.StartRun();
}
