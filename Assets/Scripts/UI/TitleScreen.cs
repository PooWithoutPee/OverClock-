using UnityEngine;

public class TitleScreen : MonoBehaviour
{
    public void StartGame() => GameSession.StartRun();

    public void QuitGame() => Application.Quit();
}
