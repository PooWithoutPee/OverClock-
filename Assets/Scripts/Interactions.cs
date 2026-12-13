public class Interactions : Singleton<Interactions>
{
    public bool PlayerIsDragging { get; set; }

    public bool PlayerCanInteract()
    {
        bool rewardScreenOpen = CardRewardSystem.Instance != null && CardRewardSystem.Instance.IsOpen;
        return !rewardScreenOpen && !ActionSystem.Instance.IsPerforming;
    }

    public bool PlayerCanHover() => !PlayerIsDragging;
}
