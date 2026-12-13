using TMPro;
using UnityEngine;

// Lives on the Dead/Victory scene canvas. Wire RETRY to RestartGame and MENU to BackToTitle.
public class GameOverScreen : MonoBehaviour
{
    [Tooltip("The 'YOU DIED' text.")]
    [SerializeField] private TMP_Text headlineText;
    [Tooltip("Optional smaller text under the headline, e.g. 'Reached Level 2 - Wave 3'.")]
    [SerializeField] private TMP_Text detailText;

    [SerializeField] private string loseHeadline = "YOU DIED";
    [SerializeField] private string winHeadline = "CRANKED TO 11!\nYOU WIN";

    private void Start()
    {
        Time.timeScale = 1f;
        if (headlineText != null) headlineText.text = GameSession.LastRunWon ? winHeadline : loseHeadline;
        if (detailText != null) detailText.text = GameSession.LastRunReachedText;
    }

    public void RestartGame() => GameSession.StartRun();

    public void BackToTitle() => GameSession.GoToTitle();
}
