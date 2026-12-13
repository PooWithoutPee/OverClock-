public class ChangeHeatGA : GameAction
{
    public int TempChange { get; private set; }
    public int OverclockChange { get; private set; }

    public ChangeHeatGA(int tempChange, int overclockChange)
    {
        TempChange = tempChange;
        OverclockChange = overclockChange;
    }
}
