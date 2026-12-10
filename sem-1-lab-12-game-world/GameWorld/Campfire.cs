
public class Campfire : GameObject
{
    private const int Healing = 5;

    public override char MapSymbol => 'F';

    public Campfire(int x, int y) : base(x, y)
    {
    }

    public override string Interact(Player player)
    {
        if (player.Health == Player.MaxHealth)
        {
            return "У игрока уже полное здоровье.";
        }

        player.Heal(Healing);

        return $"Костёр восстановил 5 здоровья. Здоровье: {player.Health}.";
    }
}
