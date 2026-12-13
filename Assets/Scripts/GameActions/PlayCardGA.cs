public class PlayCardGA : GameAction
{
    public EnemyView ManualTarget { get; private set; }
    public Card Card { get; set; }

    public PlayCardGA(Card card, EnemyView target = null)
    {
        Card = card;
        ManualTarget = target;
    }
}
